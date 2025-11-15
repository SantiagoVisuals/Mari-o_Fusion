using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    // 👇 aquí definimos cuántos puntos se necesitan para ganar
    private const int POINTS_TO_WIN = 3;

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        Player[] players = FindObjectsOfType<Player>();
        int scoreP1 = 0;
        int scoreP2 = 0;
        Player winner = null;

        foreach (Player p in players)
        {
            if (p.PlayerNumber == 1)
                scoreP1 = p.Score;
            else if (p.PlayerNumber == 2)
                scoreP2 = p.Score;

            // 👇 solo ganan cuando llegan a 3
            if (p.Score >= POINTS_TO_WIN && winner == null)
            {
                winner = p;
            }
        }

        GameManager.Instance.UpdateScoreUI(scoreP1, scoreP2);

        if (!GameManager.Instance.IsGameOver && winner != null)
        {
            GameManager.Instance.EndGame(winner);
        }
    }
}
