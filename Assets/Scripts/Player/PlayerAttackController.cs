using UnityEngine;

public class PlayerAttackController : MonoBehaviour
{
  [Header("Attack")]
  [SerializeField] private float _attackCooldown = 0.25f;
  [SerializeField] private Vector3 _slashOffset = new Vector3(0.8f, 0f, 0f);
  private float _attackTimer;
  public bool IsAttacking { get; private set; }

  [Header("References")]
  [SerializeField] private PlayerInput _input;
  [SerializeField] private SpriteRenderer _spriteRenderer;
  [SerializeField] private GameObject _slashPrefab;


  private void Update()
  {
    if (_attackTimer > 0)
    {
      _attackTimer -= Time.deltaTime;
    }

    if (_input.AttackPressed)
    {
      _input.ConsumeAttack();
      Attack();
    }
  }

  private void Attack()
  {
    if (_attackTimer > 0) return;

    _attackTimer = _attackCooldown;
    IsAttacking = true;

    Vector3 offset = _slashOffset;
    float direction = _spriteRenderer.flipX ? -1f : 1f;
    offset.x *= direction;

    GameObject slashObj = Instantiate(_slashPrefab, transform.position + offset, transform.rotation);
    slashObj.transform.SetParent(transform);
    slashObj.GetComponentInChildren<SpriteRenderer>().flipX = _spriteRenderer.flipX;

    SlashEffect slashEffect = slashObj.GetComponent<SlashEffect>();
    slashEffect.OnHit += HandleSlashHit;

    float halfWidth = slashObj.transform.localScale.x / 2f;
    slashObj.transform.localPosition += slashObj.transform.right * halfWidth * direction;
  }

  private void HandleSlashHit(Damageable damageable)
  {
    damageable.TakeDamage(1);
  }
}
