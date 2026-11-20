using System.Collections;
using UnityEngine;
public class LessonJudge : MonoBehaviour, Lesson
{
    [SerializeField] float lessonTime = 150f;
    [SerializeField] int maxWarnings = 3;
    [SerializeField] int cleanPlateWarnings = 1;
    [SerializeField] GameObject progressBar;
    [SerializeField] GameObject clock;
    [SerializeField] GameObject warningMarks;
    [SerializeField] GameObject resultPanel;
    [SerializeField] Behaviour[] stopWhenOver = new Behaviour[0];
    Progress progress;
    Clock timer;
    Warning marks;
    Result result;
    int warnings;
    string lastReason = "";
    bool over;
    Coroutine countdown;
    public bool IsOver => over;
    void Awake()
    {
        progress = progressBar.GetComponent<Progress>();
        timer = clock.GetComponent<Clock>();
        marks = warningMarks.GetComponent<Warning>();
        result = resultPanel.GetComponent<Result>();
        Time.timeScale = 1f;
        timer.SetTimeLeft(lessonTime);
        marks.SetWarnings(0);
        result.HideResult();
    }
    void Start() => countdown = StartCoroutine(Countdown());
    IEnumerator Countdown()
    {
        float end = Time.time + lessonTime;
        while (Time.time < end && progress.CurrentProgress < 100f)
        {
            timer.SetTimeLeft(end - Time.time);
            yield return null;
        }
        timer.SetTimeLeft(end - Time.time);
        countdown = null;
        EndLesson();
    }
    public void AddWarning(string reason)
    {
        if (over) return;
        warnings++;
        lastReason = reason;
        marks.SetWarnings(warnings);
        marks.ShowReason(reason);
        if (warnings >= maxWarnings) EndLesson();
    }
    void EndLesson()
    {
        if (over) return;
        over = true;
        if (countdown != null) StopCoroutine(countdown);
        countdown = null;
        foreach (Behaviour behaviour in stopWhenOver)
        {
            if (behaviour != null) behaviour.enabled = false;
        }
        Time.timeScale = 0f;
        float eaten = progress.CurrentProgress;
        Grade grade = Judge(eaten);
        result.ShowResult(grade, eaten, warnings, Note(grade, eaten));
    }
    Grade Judge(float eaten)
    {
        if (warnings >= maxWarnings) return Grade.Caught;
        if (eaten < progress.PassPercent) return Grade.Unfinished;
        if (eaten < 100f) return Grade.Pass;
        if (warnings == 0) return Grade.Ghost;
        if (warnings <= cleanPlateWarnings) return Grade.CleanPlate;
        return Grade.Pass;
    }
    string Note(Grade grade, float eaten)
    {
        if (grade == Grade.Caught) return "Third warning: " + lastReason;
        if (grade == Grade.Unfinished) return "The bell rang. Swallow " + Percent(progress.PassPercent - eaten) + " more to pass.";
        if (grade == Grade.Ghost) return "Not a single warning. The teacher never knew!";
        if (grade == Grade.CleanPlate) return "Finish with no warnings for 3 stars.";
        if (eaten >= 100f) return "Finish with " + WarningText(cleanPlateWarnings) + " or fewer for 2 stars.";
        if (warnings > cleanPlateWarnings) return "Finish everything with " + WarningText(cleanPlateWarnings) + " or fewer for 2 stars.";
        return "Swallow the last " + Percent(100f - eaten) + " for 2 stars.";
    }
    string Percent(float amount) => Mathf.CeilToInt(amount) + "%";
    string WarningText(int count)
    {
        if (count == 1) return count + " warning";
        return count + " warnings";
    }
}
