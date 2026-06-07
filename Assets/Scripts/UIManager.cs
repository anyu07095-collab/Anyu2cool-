using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Image player1HealthBar;
    public Image player2HealthBar;
    public Text scoreText;

    private FighterController player1;
    private FighterController player2;

    void Start()
    {
        player1 = FindGameObjectWithTag("Player1").GetComponent<FighterController>();
        player2 = FindGameObjectWithTag("Player2").GetComponent<FighterController>();
    }

    void Update()
    {
        if (player1 != null)
            player1HealthBar.fillAmount = player1.GetHealthPercent();

        if (player2 != null)
            player2HealthBar.fillAmount = player2.GetHealthPercent();
    }
}
