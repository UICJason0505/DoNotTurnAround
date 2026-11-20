using UnityEngine;
using UnityEngine.UI;
public class LessonClock : MonoBehaviour, Clock
{
    [SerializeField] float timeLeft = 150f;
    [SerializeField] Text label;
    int shownSeconds = -1;
    public float TimeLeft => timeLeft;
    public void SetTimeLeft(float seconds)
    {
        timeLeft = Mathf.Max(0f, seconds);
        int whole = Mathf.CeilToInt(timeLeft);
        if (whole != shownSeconds) Apply();
    }
    void OnValidate() => Apply();
    void Apply()
    {
        if (label == null) return;
        shownSeconds = Mathf.CeilToInt(timeLeft);
        label.text = shownSeconds / 60 + ":" + (shownSeconds % 60).ToString("00");
    }
}
