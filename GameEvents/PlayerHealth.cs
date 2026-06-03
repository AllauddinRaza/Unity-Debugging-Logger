using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    void Start()
    {
        currentHealth = maxHealth;
        GameEvents.PlayerHealthChanged(currentHealth);
    }

   public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        GameEvents.PlayerHealthChanged(currentHealth);
        if(currentHealth < 0)
        {
            GameEvents.PlayerDied();
        }
    }
}
