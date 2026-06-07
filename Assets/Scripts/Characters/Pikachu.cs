using UnityEngine;

public class Pikachu : FighterController
{
    public float thunderCooldown = 2f;
    private float lastThunderTime = 0f;

    void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.E) && Time.time - lastThunderTime > thunderCooldown)
        {
            CastThunder();
            lastThunderTime = Time.time;
        }
    }

    private void CastThunder()
    {
        Debug.Log("Pikachu uses Thunder!");
        // TODO: Implement thunder attack
    }
}
