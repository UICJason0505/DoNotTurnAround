using UnityEngine;
using UnityEngine.UI;
public class SnackAudio : MonoBehaviour, SnackSound
{
    enum CaptionType { None, Open, Chewing }
    [SerializeField] float openTime = 1.95f;
    [SerializeField] GameObject caption;
    [SerializeField] Text captionText;
    [SerializeField] string openText = "Opening the bag...";
    [SerializeField] string chewText = "Chewing...";
    [SerializeField] CaptionType shownType = CaptionType.None;
    bool chewing;
    void Awake() => ShowCaption(CaptionType.None);
    public void PlayOpen()
    {
        ShowCaption(CaptionType.Open);
        CancelInvoke(nameof(AfterOpen));
        Invoke(nameof(AfterOpen), openTime);
    }
    public void StartChewing()
    {
        chewing = true;
        ShowCaption(CaptionType.Chewing);
    }
    public void StopChewing()
    {
        chewing = false;
        if (shownType == CaptionType.Chewing) ShowCaption(CaptionType.None);
    }
    void AfterOpen()
    {
        if (chewing)
            ShowCaption(CaptionType.Chewing);
        else
            ShowCaption(CaptionType.None);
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
        if (this != null) ShowCaption(shownType);
    }
#endif
    void ShowCaption(CaptionType type)
    {
        shownType = type;
        if (caption == null || captionText == null) return;
        if (type == CaptionType.Open)
            captionText.text = openText;
        else if (type == CaptionType.Chewing)
            captionText.text = chewText;
        else
            captionText.text = "";
        caption.SetActive(type != CaptionType.None);
    }
}
