using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public enum Side { LeftGoal, RightGoal }
    public Side side;

    public GameManager gm;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;

        if (side == Side.LeftGoal)
        {
            gm.RightScored();
        }
        else
        {
            gm.LeftScored();
        }
    }
}
