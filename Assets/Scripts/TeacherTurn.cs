using System.Collections;
using UnityEngine;
public class TeacherTurn : MonoBehaviour, Teacher
{
    [SerializeField] TeacherState state = TeacherState.Writing;
    [SerializeField] float writeFrameTime = 0.35f;
    Pose pose;
    Coroutine writing;
    public TeacherState CurrentState => state;
    public bool IsWatching => state == TeacherState.Facing;
    public void SetState(TeacherState newState)
    {
        state = newState;
        if (pose == null) pose = GetComponent<Pose>();
        if (writing != null) StopCoroutine(writing);
        writing = null;
        if (state == TeacherState.Writing)
            writing = StartCoroutine(WriteLoop());
        else if (state == TeacherState.FakeTell)
            pose.SetPose(PoseType.FakeTell);
        else if (state == TeacherState.Tell)
            pose.SetPose(PoseType.Turning);
        else if (state == TeacherState.Grace)
            pose.SetPose(PoseType.FacingSquint);
        else if (state == TeacherState.Facing)
            pose.SetPose(PoseType.Facing);
    }
    IEnumerator WriteLoop()
    {
        while (true)
        {
            pose.SetPose(PoseType.WritingA);
            yield return new WaitForSeconds(writeFrameTime);
            pose.SetPose(PoseType.WritingB);
            yield return new WaitForSeconds(writeFrameTime);
        }
    }
    void OnValidate()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall -= ApplyAfterValidate;
        UnityEditor.EditorApplication.delayCall += ApplyAfterValidate;
#endif
    }
#if UNITY_EDITOR
    void ApplyAfterValidate()
    {
        if (this != null && !Application.isPlaying) SetState(state);
    }
#endif
}
