using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject m_gameOverUI;
    [SerializeField] private TextMeshProUGUI pointsText;

    private int m_points = 0;

    public void GameOver()
    {
        Time.timeScale = 0f;
        m_gameOverUI.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Game");
        Time.timeScale = 1f;
    }

    public void AddPoints()
    {
        m_points++;
        pointsText.text = m_points.ToString();
    }
}
