public enum PoseType { WritingA, WritingB, FakeTell, Turning, FacingSquint, Facing }
public interface Pose
{
    PoseType CurrentPose { get; }
    void SetPose(PoseType pose);
}
public interface Progress
{
    float CurrentProgress { get; }
    void SetProgress(float percent);
}
public interface Food
{
    float Remaining { get; }
    void SetRemaining(float percent);
}
public interface SnackSound
{
    void PlayOpen();
    void StartChewing();
    void StopChewing();
}
public enum TeacherState { Writing, FakeTell, Tell, Grace, Facing }
public interface Teacher
{
    TeacherState CurrentState { get; }
    bool IsWatching { get; }
    void SetState(TeacherState state);
}
public enum NoiseState { Quiet, Window, Warning }
public interface Noise
{
    NoiseState CurrentNoise { get; }
    bool IsMasked { get; }
    void SetNoise(NoiseState state);
}
public interface Charge
{
    void ShowCharge(float amount, string label, UnityEngine.Color color);
    void HideCharge();
}
public interface Mouth
{
    bool IsCharging { get; }
    bool HasFood { get; }
    bool IsEating { get; }
    float ChewPercent { get; }
}
