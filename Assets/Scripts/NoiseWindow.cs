using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class NoiseWindow : MonoBehaviour, Noise
{
    [SerializeField] NoiseState state = NoiseState.Quiet;
    [SerializeField] float warningTime = 0.5f;
    [SerializeField] GameObject caption;
    [SerializeField] Text captionText;
    [SerializeField] string windowCaption = "BRRRRRR! Nobody can hear you.";
    [SerializeField] string warningCaption = "The drill is about to stop...";
    Coroutine ending;
    public NoiseState CurrentNoise => state;
    public bool IsMasked => state != NoiseState.Quiet;
    void Awake() => SetNoise(NoiseState.Quiet);
    public void SetNoise(NoiseState newState)
    {
        state = newState;
        if (ending != null) StopCoroutine(ending);
        ending = null;
        if (state == NoiseState.Warning) ending = StartCoroutine(EndAfterWarning());
        if (caption == null || captionText == null) return;
        if (state == NoiseState.Window)
            captionText.text = windowCaption;
        else if (state == NoiseState.Warning)
            captionText.text = warningCaption;
        else
            captionText.text = "";
        caption.SetActive(state != NoiseState.Quiet);
    }
    IEnumerator EndAfterWarning()
    {
        yield return new WaitForSeconds(warningTime);
        ending = null;
        SetNoise(NoiseState.Quiet);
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
        if (this != null && !Application.isPlaying) SetNoise(state);
    }
#endif
}
