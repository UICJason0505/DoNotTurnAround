using System.Collections;
using UnityEngine;
public class TeacherRoutine : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] GameObject lesson;
    [SerializeField] float minWriteTime = 4f;
    [SerializeField] float maxWriteTime = 9f;
    [SerializeField, Range(0f, 1f)] float fakeTellChance = 0.3f;
    [SerializeField] float tellTime = 0.8f;
    [SerializeField] float graceTime = 0.3f;
    [SerializeField] float minFacingTime = 2f;
    [SerializeField] float maxFacingTime = 4f;
    [SerializeField] string caughtReason = "The teacher saw you eating!";
    Teacher teacher;
    Mouth mouth;
    Lesson judge;
    void Start()
    {
        teacher = GetComponent<Teacher>();
        mouth = player.GetComponent<Mouth>();
        judge = lesson.GetComponent<Lesson>();
        StartCoroutine(Routine());
    }
    IEnumerator Routine()
    {
        while (!judge.IsOver)
        {
            teacher.SetState(TeacherState.Writing);
            yield return new WaitForSeconds(Random.Range(minWriteTime, maxWriteTime));
            if (Random.value < fakeTellChance)
            {
                teacher.SetState(TeacherState.FakeTell);
                yield return new WaitForSeconds(tellTime);
                continue;
            }
            teacher.SetState(TeacherState.Tell);
            yield return new WaitForSeconds(tellTime);
            teacher.SetState(TeacherState.Grace);
            yield return new WaitForSeconds(graceTime);
            teacher.SetState(TeacherState.Facing);
            float facingEnd = Time.time + Random.Range(minFacingTime, maxFacingTime);
            bool warned = false;
            while (Time.time < facingEnd && !judge.IsOver)
            {
                if (!warned && mouth.IsEating)
                {
                    judge.AddWarning(caughtReason);
                    warned = true;
                }
                yield return null;
            }
        }
    }
}
