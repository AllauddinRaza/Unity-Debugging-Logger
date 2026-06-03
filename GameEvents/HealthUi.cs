using UnityEngine;

public class HealthUI : MonoBehaviour
{
    public GameObject HealthPanael;
    private void OnEnable()
    {
        GameEvents.OnPlayerHealthChange += UpdateHealthUI;
        GameEvents.OnPlayerDied += ShowDeathScreen;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerHealthChange -= UpdateHealthUI;
        GameEvents.OnPlayerDied -= ShowDeathScreen;
    }

    private void UpdateHealthUI(int health)
    {
        Debug.Log("UI Updated: " + health);
    }

    private void ShowDeathScreen()
    {
        Debug.Log("Player Died - Show Game Over UI");
    }
}