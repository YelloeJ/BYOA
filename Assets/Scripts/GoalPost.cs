using UnityEngine;

public class GoalPost : MonoBehaviour
{
    public Team goalType;
    public string ballTag = "SoccerBall";

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == ballTag)
        {
            GameManager.Instance.GoalScored();
        }
    }
}
