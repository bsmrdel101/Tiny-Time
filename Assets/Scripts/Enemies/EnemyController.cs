using UnityEngine;

public class EnemyController : MonoBehaviour
{
  private LevelManager _levelManager;


  private void Start()
  {
    _levelManager = FindFirstObjectByType<LevelManager>();

    GetComponent<Damageable>().OnDeath += () =>
    {
      _levelManager.EnemyKilled();
      Destroy(gameObject);
    };
  }
}
