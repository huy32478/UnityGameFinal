using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int wave = 1;
    public int enemyKilled = 0;
    public int meteorDestroyed = 0;

    public TextMeshProUGUI waveText;
    public TextMeshProUGUI enemyKilledText;
    public TextMeshProUGUI meteorDestroyedText;

    public GameObject gameOverPanel;

    public TextMeshProUGUI currentEnemyText;
    public TextMeshProUGUI currentMeteorText;
    public TextMeshProUGUI currentWaveText;

    public TextMeshProUGUI bestEnemyText;
    public TextMeshProUGUI bestMeteorText;
    public TextMeshProUGUI bestWaveText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        UpdateUI();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void AddEnemyKill()
    {
        enemyKilled++;
        UpdateUI();
    }

    public void AddMeteorDestroyed()
    {
        meteorDestroyed++;
        UpdateUI();
    }

    public void SetWave(int newWave)
    {
        wave = newWave;
        UpdateUI();
    }

    void UpdateUI()
    {
        waveText.text = "Wave: " + wave;
        enemyKilledText.text = enemyKilled + "x";
        meteorDestroyedText.text = meteorDestroyed + "x";
    }

    public void SaveHighscore()
    {
        if (enemyKilled > PlayerPrefs.GetInt("BestEnemyKilled", 0))
        {
            PlayerPrefs.SetInt("BestEnemyKilled", enemyKilled);
        }

        if (meteorDestroyed > PlayerPrefs.GetInt("BestMeteorDestroyed", 0))
        {
            PlayerPrefs.SetInt("BestMeteorDestroyed", meteorDestroyed);
        }

        if (wave > PlayerPrefs.GetInt("BestWave", 0))
        {
            PlayerPrefs.SetInt("BestWave", wave);
        }

        PlayerPrefs.Save();
    }

    public void ShowGameOver()
    {
        Time.timeScale = 0f;

        SaveHighscore();

        gameOverPanel.SetActive(true);

        currentEnemyText.text = "x" + enemyKilled;
        currentMeteorText.text = "x" + meteorDestroyed;
        currentWaveText.text = "Wave: " + wave;

        bestEnemyText.text = "x" + PlayerPrefs.GetInt("BestEnemyKilled", 0);
        bestMeteorText.text = "x" + PlayerPrefs.GetInt("BestMeteorDestroyed", 0);
        bestWaveText.text = "Wave: " + PlayerPrefs.GetInt("BestWave", 0);
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene");
    }
}