using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
  [Header("Movement")]
  [SerializeField] private float _moveSpeed = 6f;
  [SerializeField] private float _jumpForce = 16f;
  [SerializeField] private float _jumpBufferTime = 0.2f;
  [SerializeField] private float _coyoteTime = 0.1f;
  [SerializeField] private float _jumpCutMultiplier = 0.5f;
  [SerializeField] private float _fallMultiplier = 1.3f;
  [SerializeField] private float _downwardInputThreshold = 0.8f;
  [SerializeField] private float _maxFallSpeed = 20f;
  private bool _isGrounded;
  private float _jumpBufferCounter;
  private float _coyoteTimeCounter;
  private bool _facingRight = true;

  [Header("Ground Check")]
  [SerializeField] private Transform _groundCheck;
  [SerializeField] private float _groundCheckRadius = 0.2f;
  [SerializeField] private LayerMask _groundLayer;

  [Header("References")]
  [SerializeField] private Rigidbody2D _rb;
  [SerializeField] private PlayerInput _playerInput;
  [SerializeField] private SpriteRenderer _spriteRenderer;
  [SerializeField] private Animator _animator;


  private void Update()
  {
    _isGrounded = Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundLayer);

    if (_isGrounded)
    {
      _coyoteTimeCounter = _coyoteTime;
    }
    else
    {
      _coyoteTimeCounter -= Time.deltaTime;
    }

    if (_playerInput.JumpPressed)
    {
      _jumpBufferCounter = _jumpBufferTime;
      _playerInput.ConsumeJump();
    }
    else
    {
      _jumpBufferCounter -= Time.deltaTime;
    }

    if (_jumpBufferCounter > 0f && _coyoteTimeCounter > 0f)
    {
      Jump();
      _jumpBufferCounter = 0f;
      _coyoteTimeCounter = 0f;
    }

    if (_playerInput.JumpReleased)
    {
      if (_rb.linearVelocity.y > 0f)
      {
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * _jumpCutMultiplier);
      }

      _playerInput.ConsumeJumpRelease();
    }
  }

  private void FixedUpdate()
  {
    _rb.linearVelocity = new Vector2(_playerInput.Horizontal * _moveSpeed, _rb.linearVelocity.y);
    if (_playerInput.Horizontal > 0)
      _facingRight = true;
    else if (_playerInput.Horizontal < 0)
      _facingRight = false;

    _spriteRenderer.flipX = !_facingRight;

    if (_playerInput.Horizontal == 0)
      _animator.SetBool("IsWalking", false);
    else
      _animator.SetBool("IsWalking", true);

    ApplyFallMultiplier();
  }

  private void Jump()
  {
    _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);
  }

  private void ApplyFallMultiplier()
  {
    if (_playerInput.Vertical < -_downwardInputThreshold && _rb.linearVelocity.y < 0f)
    {
      _rb.linearVelocity = new Vector2(
        _rb.linearVelocity.x,
        Mathf.Max(_rb.linearVelocity.y * _fallMultiplier, -_maxFallSpeed)
      );
    }
  }
}
