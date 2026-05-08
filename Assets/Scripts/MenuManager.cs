using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject highscorePanel;

    public TextMeshProUGUI enemyHighscoreText;
    public TextMeshProUGUI meteorHighscoreText;
    public TextMeshProUGUI waveHighscoreText;

    void Start()
    {
        ShowMainMenu();
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void ShowHighscore()
    {
        mainMenuPanel.SetActive(false);
        highscorePanel.SetActive(true);

        int enemy = PlayerPrefs.GetInt("BestEnemyKilled", 0);
        int meteor = PlayerPrefs.GetInt("BestMeteorDestroyed", 0);
        int wave = PlayerPrefs.GetInt("BestWave", 0);

        enemyHighscoreText.text = "x" + enemy;
        meteorHighscoreText.text = "x" + meteor;
        waveHighscoreText.text = "Waves Survived: " + wave;
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        highscorePanel.SetActive(false);
    }
}