using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int player1Score = 0;
    private int player2Score = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void AddScore(int playerNumber, int points)
    {
        if (playerNumber == 1)
            player1Score += points;
        else if (playerNumber == 2)
            player2Score += points;

        Debug.Log($"Player 1: {player1Score} | Player 2: {player2Score}");
    }

    public void ResetGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
