using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class SnackAudio : MonoBehaviour, SnackSound
{
    enum CaptionType { None, Chewing }
    [SerializeField] GameObject caption;
    [SerializeField] Text captionText;
    [SerializeField] string chewText = "Chewing...";
    [SerializeField] AudioSource chewSource, chargeSource;
    [SerializeField] AudioClip[] crunchClips = new AudioClip[0];
    [SerializeField] float crunchGap = 0.15f;
    [SerializeField] AudioClip chargeClip;
    [SerializeField] float[] chargePitches = { 1f, 1.25f, 1.5f };
    Coroutine crunching;
    void Awake() => ShowCaption(CaptionType.None);
    public void StartChewing()
    {
        ShowCaption(CaptionType.Chewing);
        if (crunching != null) StopCoroutine(crunching);
        crunching = StartCoroutine(Crunching());
    }
    public void StopChewing()
    {
        ShowCaption(CaptionType.None);
        if (crunching != null) StopCoroutine(crunching);
        crunching = null;
        chewSource.Stop();
    }
    public void ChargeStep(int size)
    {
        chargeSource.pitch = chargePitches[Mathf.Clamp(size, 0, chargePitches.Length - 1)];
        chargeSource.PlayOneShot(chargeClip);
    }
    IEnumerator Crunching()
    {
        int last = -1;
        while (true)
        {
            int pick = Random.Range(0, crunchClips.Length);
            if (pick == last) pick = (pick + 1) % crunchClips.Length;
            last = pick;
            chewSource.PlayOneShot(crunchClips[pick]);
            yield return new WaitForSeconds(crunchClips[pick].length + crunchGap);
        }
    }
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
