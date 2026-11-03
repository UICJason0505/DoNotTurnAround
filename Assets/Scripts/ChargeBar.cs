using UnityEngine;
using UnityEngine.UI;
public class ChargeBar : MonoBehaviour, Charge
{
    [SerializeField] Image fill;
    [SerializeField] Text label;
    public void ShowCharge(float amount, string text, Color color)
    {
        fill.fillAmount = amount;
        fill.color = color;
        label.text = text;
        gameObject.SetActive(true);
    }
    public void HideCharge() => gameObject.SetActive(false);
}
