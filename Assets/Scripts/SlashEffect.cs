using System;
using UnityEngine;

public class SlashEffect : MonoBehaviour
{
  public event Action<Damageable> OnHit;

  [SerializeField] private float _duration = 0.2f;
  private float _timer;


  private void OnEnable()
  {
    _timer = _duration;
  }

  private void Update()
  {
    _timer -= Time.deltaTime;

    if (_timer <= 0)
    {
      Destroy(gameObject);
    }
  }

  public void OnTriggerEnter2D(Collider2D other)
  {
    Damageable damageable = other.GetComponent<Damageable>();
    if (!damageable) return;

    OnHit?.Invoke(damageable);
  }
}
