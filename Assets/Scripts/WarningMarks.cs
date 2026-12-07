using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class WarningMarks : MonoBehaviour, Warning
{
    [SerializeField] Image[] marks = new Image[3];
    [SerializeField] Color emptyColor = new Color(1f, 1f, 1f, 0.45f);
    [SerializeField] Color warnedColor = new Color(1f, 0.5f, 0.45f);
    [SerializeField] GameObject banner;
    [SerializeField] Text bannerText;
    [SerializeField] float reasonTime = 2f;
    int count;
    Coroutine hiding;
    public int WarningCount => count;
    void Awake() => banner.SetActive(false);
    public void SetWarnings(int newCount)
    {
        count = Mathf.Max(0, newCount);
        Apply();
    }
    public void ShowReason(string reason)
    {
        bannerText.text = "WARNING! " + reason;
        banner.SetActive(true);
        if (hiding != null) StopCoroutine(hiding);
        hiding = StartCoroutine(HideReason());
    }
    IEnumerator HideReason()
    {
        yield return new WaitForSecondsRealtime(reasonTime);
        hiding = null;
        banner.SetActive(false);
    }
    void Apply()
    {
        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] == null) continue;
            if (i < count)
                marks[i].color = warnedColor;
            else
                marks[i].color = emptyColor;
        }
    }
}
