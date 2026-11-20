using UnityEngine;
using UnityEngine.UI;
public class SnackAudio : MonoBehaviour, SnackSound
{
    enum CaptionType { None, Chewing }
    [SerializeField] GameObject caption;
    [SerializeField] Text captionText;
    [SerializeField] string chewText = "Chewing...";
    [SerializeField] CaptionType shownType = CaptionType.None;
    void Awake() => ShowCaption(CaptionType.None);
    public void StartChewing() => ShowCaption(CaptionType.Chewing);
    public void StopChewing() => ShowCaption(CaptionType.None);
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
        if (this != null) ShowCaption(shownType);
    }
#endif
    void ShowCaption(CaptionType type)
    {
        shownType = type;
        if (caption == null || captionText == null) return;
        if (type == CaptionType.Chewing)
            captionText.text = chewText;
        else
            captionText.text = "";
        caption.SetActive(type != CaptionType.None);
    }
}
