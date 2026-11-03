using System.Collections;
using UnityEngine;
public class TeacherRoutine : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] float minWriteTime = 4f;
    [SerializeField] float maxWriteTime = 9f;
    [SerializeField] float tellTime = 0.8f;
    [SerializeField] float graceTime = 0.3f;
    [SerializeField] float minFacingTime = 2f;
    [SerializeField] float maxFacingTime = 4f;
    Teacher teacher;
    Mouth mouth;
    void Start()
    {
        teacher = GetComponent<Teacher>();
        mouth = player.GetComponent<Mouth>();
        StartCoroutine(Routine());
    }
    IEnumerator Routine()
    {
        while (true)
        {
            teacher.SetState(TeacherState.Writing);
            yield return new WaitForSeconds(Random.Range(minWriteTime, maxWriteTime));
            teacher.SetState(TeacherState.Tell);
            yield return new WaitForSeconds(tellTime);
            teacher.SetState(TeacherState.Grace);
            yield return new WaitForSeconds(graceTime);
            teacher.SetState(TeacherState.Facing);
            float facingEnd = Time.time + Random.Range(minFacingTime, maxFacingTime);
            while (Time.time < facingEnd)
            {
                if (mouth.IsEating)
                {
                    QuitGame();
                    yield break;
                }
                yield return null;
            }
        }
    }
    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
