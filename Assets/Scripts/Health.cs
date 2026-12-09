using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [SerializeField]
    private Slider healthSlider;
    [SerializeField]
    private UnityEvent onDeath;
    [SerializeField]
    private UnityEvent OnTakeDamage;
    [SerializeField]
    private LossHealthEvent[] lossHealthEvents;
    private float CurrentHealth;
    private float maxHealth;
    public bool IsDead => CurrentHealth <= 0;
    public void SetMaxHealth(float health)
    {
        maxHealth = health;
    }
    public void Initialize()
    {
        InitializeLossHealthEvents();
        CurrentHealth = maxHealth;
        UpdateHealthSlider();
    }
    private void UpdateHealthSlider()
    {
        healthSlider.value = CurrentHealth / maxHealth; 
    }
    public void Die()
    {
        TakeDamage(CurrentHealth);
    }
    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
        OnTakeDamage?.Invoke();
        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            onDeath?.Invoke();
        }
        UpdateHealthSlider();
        CheckLossHealthEvents();
    }
    public void CheckLossHealthEvents()
    {
        foreach (var lossHealthEvent in lossHealthEvents)
        {
            if (!lossHealthEvent.hasTriggered && CurrentHealth / maxHealth <=lossHealthEvent.healthPercentage && !IsDead)
            {
                lossHealthEvent.hasTriggered = true;
                lossHealthEvent.onHealthLost?.Invoke();
            }
        }
    }
    public void InitializeLossHealthEvents()
    {
        foreach (var lossHealthEvent in lossHealthEvents)
        {
            lossHealthEvent.hasTriggered = false;
        }
    }
}
[System.Serializable]
public class LossHealthEvent
{
    [Range(0f, 1f)]
    public float healthPercentage;
    public UnityEvent onHealthLost;
    [HideInInspector]
    public bool hasTriggered;
}
