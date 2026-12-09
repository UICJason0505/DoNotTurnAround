using UnityEngine;
public class MoveHint : MonoBehaviour, NextMove
{
    [SerializeField] GameObject bite, swallow;
    MoveType move;
    public MoveType CurrentMove => move;
    public void SetMove(MoveType newMove)
    {
        move = newMove;
        bite.SetActive(move == MoveType.Bite);
        swallow.SetActive(move == MoveType.Swallow);
    }
}
