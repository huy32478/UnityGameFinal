using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Image healthFill;
    public PlayerHealth playerHealth;

    void Update()
    {
        float percent = (float)playerHealth.health / playerHealth.maxHealth;
        healthFill.fillAmount = percent;
    }
}