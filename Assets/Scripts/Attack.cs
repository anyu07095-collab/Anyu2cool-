using UnityEngine;

public class Attack : MonoBehaviour
{
    public float damage = 10f;
    public float cooldown = 0.5f;
    private float lastAttackTime = 0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (Time.time - lastAttackTime < cooldown)
            return;

        FighterController fighter =
            other.GetComponent<FighterController>();

        if (fighter != null)
        {
            Vector2 dir =
                (other.transform.position - transform.position).normalized;

            fighter.TakeDamage(damage, dir);
            lastAttackTime = Time.time;
        }
    }
}