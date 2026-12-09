using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerEating : MonoBehaviour, Mouth
{
    [Serializable]
    struct BiteSize
    {
        [Tooltip("Hold the bite key at least this many seconds")]
        public float minCharge;
        public float units, chewTime;
        public string label;
        public Color color;
    }
    [SerializeField] InputAction biteKey = new InputAction("Bite", InputActionType.Button, "<Keyboard>/space");
    [SerializeField] GameObject chips, progressBar, chargeBar, lesson, moveHint;
    [SerializeField] float totalUnits = 150f;
    [SerializeField] float fullCharge = 2f;
    [SerializeField] float earlySwallowCooldown = 5f;
    [SerializeField] float mostlyChewedPercent = 70f;
    [SerializeField] float mostlyChewedCooldown = 2.5f;
    [SerializeField] string earlySwallowReason = "You swallowed too early and coughed!";
    [SerializeField] string overstuffLabel = "TOO MUCH!";
    [SerializeField] Color overstuffColor = new Color(0.86f, 0.2f, 0.2f);
    [SerializeField] string overstuffReason = "You stuffed too much and dropped it!";
    [SerializeField] Color tooShortColor = new Color(0.6f, 0.6f, 0.6f);
    [SerializeField] BiteSize[] biteSizes =
    {
        new BiteSize { minCharge = 0.1f, units = 5f, chewTime = 1f, label = "SMALL", color = new Color(0.30f, 0.69f, 0.31f) },
        new BiteSize { minCharge = 0.5f, units = 12f, chewTime = 2f, label = "MEDIUM", color = new Color(0.98f, 0.75f, 0.18f) },
        new BiteSize { minCharge = 1f, units = 25f, chewTime = 3.5f, label = "LARGE", color = new Color(0.93f, 0.40f, 0.20f) }
    };
    Food food;
    SnackSound sound;
    Progress progress;
    Charge meter;
    Lesson judge;
    NextMove hint;
    float chargeStart, bagUnits, eatenUnits, mouthUnits, chewPercent, cooldownEnd;
    Coroutine charging, chewing;
    public bool IsCharging => charging != null;
    public bool HasFood => mouthUnits > 0f;
    public bool IsEating => charging != null || chewing != null;
    public float ChewPercent => chewPercent;
    void Awake()
    {
        food = chips.GetComponent<Food>();
        sound = chips.GetComponent<SnackSound>();
        progress = progressBar.GetComponent<Progress>();
        meter = chargeBar.GetComponent<Charge>();
        judge = lesson.GetComponent<Lesson>();
        hint = moveHint.GetComponent<NextMove>();
        bagUnits = totalUnits;
        eatenUnits = 0f;
        food.SetRemaining(100f);
        progress.SetProgress(0f);
        meter.HideCharge();
        hint.SetMove(MoveType.Bite);
        biteKey.performed += OnPress;
        biteKey.canceled += OnRelease;
    }
    void OnEnable() => biteKey.Enable();
    void OnDisable() => biteKey.Disable();
    void OnPress(InputAction.CallbackContext context)
    {
        if (HasFood)
            Swallow();
        else if (bagUnits > 0f && Time.time >= cooldownEnd)
        {
            chargeStart = Time.time;
            charging = StartCoroutine(Charging());
        }
    }
    void OnRelease(InputAction.CallbackContext context)
    {
        meter.HideCharge();
        if (charging == null) return;
        StopCoroutine(charging);
        charging = null;
        int pick = PickBite(Time.time - chargeStart);
        if (pick >= 0) TakeBite(biteSizes[pick]);
    }
    IEnumerator Charging()
    {
        int heard = -1;
        while (true)
        {
            float held = Time.time - chargeStart;
            if (held >= fullCharge)
            {
                Overstuff();
                yield break;
            }
            float amount = Mathf.Clamp01(held / fullCharge);
            int pick = PickBite(held);
            if (pick > heard)
            {
                heard = pick;
                sound.ChargeStep(pick);
            }
            if (pick >= 0)
                meter.ShowCharge(amount, biteSizes[pick].label, biteSizes[pick].color);
            else
                meter.ShowCharge(amount, "", tooShortColor);
            yield return null;
        }
    }
    void Overstuff()
    {
        charging = null;
        meter.ShowCharge(1f, overstuffLabel, overstuffColor);
        judge.AddWarning(overstuffReason);
    }
    int PickBite(float held)
    {
        int pick = -1;
        for (int i = 0; i < biteSizes.Length; i++)
        {
            if (held >= biteSizes[i].minCharge && (pick < 0 || biteSizes[i].minCharge > biteSizes[pick].minCharge))
                pick = i;
        }
        return pick;
    }
    void TakeBite(BiteSize bite)
    {
        mouthUnits = Mathf.Min(bite.units, bagUnits);
        bagUnits -= mouthUnits;
        food.SetRemaining(bagUnits / totalUnits * 100f);
        chewPercent = 0f;
        hint.SetMove(MoveType.Swallow);
        chewing = StartCoroutine(Chew(bite.chewTime));
    }
    IEnumerator Chew(float chewTime)
    {
        sound.StartChewing();
        while (chewPercent < 100f)
        {
            yield return null;
            chewPercent = Mathf.Min(100f, chewPercent + 100f / chewTime * Time.deltaTime);
        }
        sound.StopChewing();
        chewing = null;
    }
    void Swallow()
    {
        bool early = false;
        if (chewing != null)
        {
            StopCoroutine(chewing);
            if (chewPercent > mostlyChewedPercent)
                cooldownEnd = Time.time + mostlyChewedCooldown;
            else
            {
                cooldownEnd = Time.time + earlySwallowCooldown;
                early = true;
            }
        }
        chewing = null;
        sound.StopChewing();
        eatenUnits += mouthUnits;
        progress.SetProgress(eatenUnits / totalUnits * 100f);
        mouthUnits = 0f;
        chewPercent = 0f;
        hint.SetMove(MoveType.Bite);
        if (early) judge.AddWarning(earlySwallowReason);
    }
}
