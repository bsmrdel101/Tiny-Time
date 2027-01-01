using UnityEngine;

public class Key : MonoBehaviour
{
  [Header("References")]
  [SerializeField] private SpriteRenderer _spriteRenderer;
  private LevelManager _levelManager;


  private void Start()
  {
    _levelManager = FindFirstObjectByType<LevelManager>();
  }

  public void OnTriggerEnter2D(Collider2D other)
  {
    if (!other.gameObject.CompareTag("Player")) return;
    _levelManager.CollectedKey();
    _spriteRenderer.enabled = false;
  }
}
