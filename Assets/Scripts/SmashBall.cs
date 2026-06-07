using UnityEngine;

public class SmashBall : MonoBehaviour
{
    public int health = 50;

    public void Hit()
    {
        health -= 10;

        if (health <= 0)
        {
            Debug.Log("Ultimate Unlocked!");
            Destroy(gameObject);
        }
    }
}