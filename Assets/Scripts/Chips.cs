using System;
using UnityEngine;
public class Chips : MonoBehaviour, Food
{
    [Serializable]
    struct State
    {
        [Tooltip("Shown when the remaining food is below this percent")]
        public float below;
        public Sprite sprite;
    }
    [SerializeField] SpriteRenderer bag;
    [SerializeField] Sprite fullSprite;
    [SerializeField] State[] states = new State[0];
    float remaining = 100f;
    public float Remaining => remaining;
    public void SetRemaining(float percent)
    {
        remaining = Mathf.Clamp(percent, 0f, 100f);
        Apply();
    }
    void Apply()
    {
        if (bag == null) return;
        Sprite sprite = fullSprite;
        float lowest = float.MaxValue;
        foreach (var state in states)
        {
            if (remaining < state.below && state.below < lowest)
            {
                lowest = state.below;
                sprite = state.sprite;
            }
        }
        bag.sprite = sprite;
    }
}
