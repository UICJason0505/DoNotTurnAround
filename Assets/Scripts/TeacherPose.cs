using UnityEngine;
[RequireComponent(typeof(SpriteRenderer))]
public class TeacherPose : MonoBehaviour, Pose
{
    [SerializeField] Sprite[] poseSprites = new Sprite[6];
    [SerializeField] GameObject squeakMarker;
    PoseType pose;
    SpriteRenderer spriteRenderer;
    public PoseType CurrentPose => pose;
    public void SetPose(PoseType newPose)
    {
        pose = newPose;
        ApplySprite();
        if (squeakMarker != null) squeakMarker.SetActive(pose == PoseType.Turning);
    }
    void OnEnable() => SetPose(pose);
    void ApplySprite()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        int index = (int)pose;
        if (poseSprites != null && index < poseSprites.Length && poseSprites[index] != null)
            spriteRenderer.sprite = poseSprites[index];
    }
}
