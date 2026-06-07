using UnityEngine;

public class IronMan : FighterController
{
    public float repulsorCooldown = 1f;
    private float lastRepulsorTime = 0f;

    void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.E) && Time.time - lastRepulsorTime > repulsorCooldown)
        {
            FireRepulsor();
            lastRepulsorTime = Time.time;
        }
    }

    private void FireRepulsor()
    {
        Debug.Log("Iron Man fires Repulsor!");
        // TODO: Implement repulsor projectile
    }
}
