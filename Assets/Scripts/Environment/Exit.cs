using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit : MonoBehaviour
{
  private LevelManager _levelManager;


  private void Start()
  {
    _levelManager = FindFirstObjectByType<LevelManager>();
  }

  public void OnTriggerEnter2D(Collider2D other)
  {
    if (!other.gameObject.CompareTag("Player") || !_levelManager.ExitUnlocked) return;
    int currentScene = int.Parse(SceneManager.GetActiveScene().name);
    SceneManager.LoadScene((currentScene - 1).ToString());
  }
}
