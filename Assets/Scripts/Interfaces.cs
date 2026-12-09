public enum PoseType { WritingA, WritingB, FakeTell, Turning, FacingSquint, Facing }
public interface Pose
{
    PoseType CurrentPose { get; }
    void SetPose(PoseType pose);
}
public interface Progress
{
    float CurrentProgress { get; }
    float PassPercent { get; }
    void SetProgress(float percent);
}
public interface Food
{
    float Remaining { get; }
    void SetRemaining(float percent);
}
public interface SnackSound
{
    void StartChewing();
    void StopChewing();
    void ChargeStep(int size);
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
public interface Clock
{
    float TimeLeft { get; }
    void SetTimeLeft(float seconds);
}
public interface Warning
{
    int WarningCount { get; }
    void SetWarnings(int count);
    void ShowReason(string reason);
}
public enum Grade { Caught, Unfinished, Pass, CleanPlate, Ghost }
public interface Result
{
    void ShowResult(Grade grade, float eaten, int warnings, string note);
    void HideResult();
}
public interface Lesson
{
    bool IsOver { get; }
    void AddWarning(string reason);
}
public enum MoveType { Bite, Swallow }
public interface NextMove
{
    MoveType CurrentMove { get; }
    void SetMove(MoveType move);
}
