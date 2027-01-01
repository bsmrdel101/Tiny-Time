using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
  private void Start()
  {
    GetComponent<Damageable>().OnDeath += () =>
    {
      SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    };
  }
}
