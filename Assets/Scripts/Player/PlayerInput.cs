using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
  [SerializeField] private InputActionReference _moveAction;
  [SerializeField] private InputActionReference _jumpAction;
  [SerializeField] private InputActionReference _attackAction;

  public float Horizontal { get; private set; }
  public float Vertical { get; private set; }
  public bool JumpPressed { get; private set; }
  public bool JumpReleased { get; private set; }
  public bool AttackPressed { get; private set; }

  private void OnEnable()
  {
    _moveAction.action.Enable();
    _jumpAction.action.Enable();
    _attackAction.action.Enable();

    _jumpAction.action.performed += OnJumpPerformed;
    _jumpAction.action.canceled += OnJumpCanceled;
    _attackAction.action.performed += OnAttackPerformed;
  }

  private void OnDisable()
  {
    _jumpAction.action.performed -= OnJumpPerformed;
    _jumpAction.action.canceled -= OnJumpCanceled;
    _attackAction.action.performed -= OnAttackPerformed;

    _moveAction.action.Disable();
    _jumpAction.action.Disable();
    _attackAction.action.Disable();
  }

  private void Update()
  {
    Vector2 movement = _moveAction.action.ReadValue<Vector2>();
    Horizontal = movement.x;
    Vertical = movement.y;
  }

  private void OnJumpPerformed(InputAction.CallbackContext context)
  {
    JumpPressed = true;
  }

  private void OnJumpCanceled(InputAction.CallbackContext context)
  {
    JumpReleased = true;
  }

  private void OnAttackPerformed(InputAction.CallbackContext context)
  {
    AttackPressed = true;
  }

  public void ConsumeJump()
  {
    JumpPressed = false;
  }

  public void ConsumeJumpRelease()
  {
    JumpReleased = false;
  }

  public void ConsumeAttack()
  {
    AttackPressed = false;
  }
}
