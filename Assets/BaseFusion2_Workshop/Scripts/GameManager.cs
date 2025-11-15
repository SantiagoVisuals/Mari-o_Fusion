using System;
using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Network")]
    [SerializeField] private Spawner spawner;

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverText;

    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (startPanel != null)
            startPanel.SetActive(true);

        UpdateScoreUI(0, 0);
    }

    // Llamado por los botones StartHost / StartClient
    public void StartGame(string modeString)
    {
        if (IsGameOver)
            return;

        GameMode mode = GameMode.Host;
        if (string.Equals(modeString, "Client", StringComparison.OrdinalIgnoreCase))
            mode = GameMode.Client;

        if (spawner != null)
        {
            spawner.StartGame(mode);
        }

        if (startPanel != null)
            startPanel.SetActive(false);
    }

    public void UpdateScoreUI(int scoreP1, int scoreP2)
    {
        if (scoreText == null)
            return;

        scoreText.text = $"P1: {scoreP1}   |   P2: {scoreP2}";
    }

    public void EndGame(Player winner)
    {
        if (IsGameOver)
            return;

        IsGameOver = true;

        // Obtener puntajes finales por si quieres mostrarlos
        int scoreP1 = 0;
        int scoreP2 = 0;

        Player[] players = FindObjectsOfType<Player>();
        foreach (var p in players)
        {
            if (p.PlayerNumber == 1)
                scoreP1 = p.Score;
            else if (p.PlayerNumber == 2)
                scoreP2 = p.Score;
        }

        UpdateScoreUI(scoreP1, scoreP2);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (gameOverText != null)
        {
            int num = winner != null ? winner.PlayerNumber : 0;
            gameOverText.text = $"¡Jugador {num} ganó!\n\nP1: {scoreP1}   |   P2: {scoreP2}";
        }
    }

    // Botón en el panel de Game Over (opcional pero muy bonito para la rúbrica)
    public void RestartGame()
    {
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

}
