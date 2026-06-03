using System;


public static class GameEvents
{    //PlayerEvents
    public static event Action<int> OnPlayerHealthChange;
    public static event Action OnPlayerDied;
    //InventoryEvents
    public static event Action<string> OnItemPicked;
    //Combat Events 
    public static event Action<int> OnEnemyKilled;
    //Triggers


    public static void PlayerHealthChanged(int currentHealth){
        OnPlayerHealthChange?.Invoke(currentHealth);
    }
    public static void PlayerDied(){
        OnPlayerDied?.Invoke();
    }
    public static void ItemPicked(string itemName){  

        OnItemPicked?.Invoke(itemName); 
    }

    public static void EnemyKilled(int Xreward){
        OnEnemyKilled?.Invoke(Xreward);
    }
}
