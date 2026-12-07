using UnityEngine;
using UnityEngine.UI;
public class SnackAudio : MonoBehaviour, SnackSound
{
    enum CaptionType { None, Chewing }
    [SerializeField] GameObject caption;
    [SerializeField] Text captionText;
    [SerializeField] string chewText = "Chewing...";
    void Awake() => ShowCaption(CaptionType.None);
    public void StartChewing() => ShowCaption(CaptionType.Chewing);
    public void StopChewing() => ShowCaption(CaptionType.None);
    void ShowCaption(CaptionType type)
    {
        if (caption == null || captionText == null) return;
        if (type == CaptionType.Chewing)
            captionText.text = chewText;
        else
            captionText.text = "";
        caption.SetActive(type != CaptionType.None);
    }
}
