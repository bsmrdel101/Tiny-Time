using UnityEngine;
using System;

public class Damageable : MonoBehaviour
{
  public event Action<float> OnHealthChanged;
  public event Action OnDeath;
  
  [SerializeField] private float _maxHealth = 3f;
  public float CurrentHealth { get; private set; }


  private void Awake()
  {
    CurrentHealth = _maxHealth;
  }

  public void TakeDamage(float damage)
  {
    if (CurrentHealth <= 0 || damage <= 0) return;

    CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
    OnHealthChanged?.Invoke(CurrentHealth);

    if (CurrentHealth <= 0) Die();
  }

  public void Heal(float amount)
  {
    if (CurrentHealth <= 0 || amount <= 0) return;

    CurrentHealth = Mathf.Min(_maxHealth, CurrentHealth + amount);
    OnHealthChanged?.Invoke(CurrentHealth);
  }

  private void Die()
  {
    OnDeath?.Invoke();
  }
}
