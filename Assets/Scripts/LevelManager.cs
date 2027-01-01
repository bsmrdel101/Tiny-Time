using UnityEngine;

public class LevelManager : MonoBehaviour
{
  [Header("Stage")]
  [SerializeField] private Transform _spawnPoint;
  private int _totalEnemies;
  private int _enemiesKilled = 0;
  private bool _keyCollected = false;
  public bool ExitUnlocked { get; private set; } = false;

  [Header("References")]
  [SerializeField] private GameObject _playerPrefab;


  private void Start()
  {
    _totalEnemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None).Length;
    
    GameObject playerObj = Instantiate(_playerPrefab, Vector3.zero, Quaternion.identity);
    playerObj.transform.position = _spawnPoint.transform.position;
  }

  public void CollectedKey()
  {
    _keyCollected = true;
    CheckLevelComplete();
  }

  public void EnemyKilled()
  {
    _enemiesKilled += 1;
    CheckLevelComplete();
  }

  private void CheckLevelComplete()
  {
    if (!_keyCollected || _enemiesKilled != _totalEnemies) return;
    ExitUnlocked = true;
  }
}
