using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int wave = 1;
    public int enemyKilled = 0;

    public TextMeshProUGUI waveText;
    public TextMeshProUGUI enemyKilledText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddEnemyKill()
    {
        enemyKilled++;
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
    }
}