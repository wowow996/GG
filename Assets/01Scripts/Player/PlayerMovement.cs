using System.Collections;
using _01Scripts.Corelib;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private static readonly int RunHash = Animator.StringToHash("Run");

    private Rigidbody2D _rb;
    private Collider2D _bodyCollider;
    private Animator _anim;
    private PlayerHealth _health;
    
    private bool _isKnockedBack;

    [Header("Movement Settings")]
    [SerializeField] private PlayerInputSO _playerInputSO;
    [SerializeField] private float _speed = 5f;

    [Header("Shift Skill")]
    [SerializeField] private KeyCode _dashKey = KeyCode.LeftShift;
    [SerializeField] private float _dashSpeed = 14f;
    [SerializeField] private float _dashDuration = 0.16f;
    [SerializeField] private float _dashCooldown = 1.2f;
    [SerializeField] private float _dodgeInvincibleTime = 0.22f;
    [SerializeField] private float _airDashUpBoost = 5f;
    [SerializeField] private float _groundedVelocityThreshold = 0.05f;
    [SerializeField] private float _maxFallSpeed = 22f;

    [Header("Knockback")]
    [SerializeField] private float _defaultKnockbackForce = 8f;
    [SerializeField] private float _defaultKnockbackDuration = 0.2f;

    private float _moveX;
    private bool _isMovementLocked;
    private bool _isDashing;
    private float _lastMoveDirection = 1f;
    private float _lastDashTime = -999f;
    private Coroutine _knockbackCoroutine;
    private Coroutine _dashCoroutine;
    private Vector2 _previousBodyPosition;
    private bool _hasPreviousBodyPosition;
  
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _bodyCollider = GetComponent<Collider2D>();
        _anim = GetComponent<Animator>();
        _health = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        if (_playerInputSO != null)
            _playerInputSO.OnMoveKeyPressed.AddListener(HandleMovePressed);
    }

    private void OnDisable()
    {
        if (_playerInputSO != null)
            _playerInputSO.OnMoveKeyPressed.RemoveListener(HandleMovePressed);
    }

    private void HandleMovePressed(Vector2 arg0)
    {
        if (_isMovementLocked)
        {
            _moveX = 0f;
            return;
        }

        _moveX = arg0.x;

        if (Mathf.Abs(_moveX) > 0.1f)
            _lastMoveDirection = Mathf.Sign(_moveX);
    }
    
    public void SetKnockback(bool value)
    {
        _isKnockedBack = value;
    }

    public void ApplyKnockback(Vector2 sourcePosition)
    {
        ApplyKnockback(sourcePosition, _defaultKnockbackForce, _defaultKnockbackDuration);
    }

    public void ApplyKnockback(Vector2 sourcePosition, float force, float duration)
    {
        if (_rb == null)
            return;

        if (_knockbackCoroutine != null)
            StopCoroutine(_knockbackCoroutine);

        _knockbackCoroutine = StartCoroutine(KnockbackRoutine(sourcePosition, force, duration));
    }

    private void Update()
    {
        if (Input.GetKeyDown(_dashKey))
            TryDash();
    }

    private void TryDash()
    {
        if (_rb == null || _isMovementLocked || _isKnockedBack || _isDashing)
            return;

        if (Time.time - _lastDashTime < _dashCooldown)
            return;

        _lastDashTime = Time.time;

        if (_dashCoroutine != null)
            StopCoroutine(_dashCoroutine);

        _dashCoroutine = StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        _isDashing = true;
        GameAudio.PlayDash();
        _health?.SetTemporaryInvincible(_dodgeInvincibleTime);

        float direction = Mathf.Abs(_moveX) > 0.1f ? Mathf.Sign(_moveX) : _lastMoveDirection;
        bool isAirborne = Mathf.Abs(_rb.linearVelocity.y) > _groundedVelocityThreshold;
        float yVelocity = isAirborne ? Mathf.Max(_rb.linearVelocity.y, _airDashUpBoost) : _rb.linearVelocity.y;

        _rb.linearVelocity = new Vector2(direction * _dashSpeed, yVelocity);

        yield return new WaitForSeconds(_dashDuration);

        if (!_isKnockedBack)
            _rb.linearVelocity = new Vector2(_moveX * _speed, _rb.linearVelocity.y);

        _isDashing = false;
        _dashCoroutine = null;
    }

    private IEnumerator KnockbackRoutine(Vector2 sourcePosition, float force, float duration)
    {
        _isKnockedBack = true;

        Vector2 direction = ((Vector2)transform.position - sourcePosition).normalized;
        if (direction.sqrMagnitude < 0.01f)
            direction = transform.right;

        direction.y = Mathf.Max(direction.y, 0.35f);
        direction.Normalize();

        _rb.linearVelocity = Vector2.zero;
        _rb.AddForce(direction * force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(duration);

        _isKnockedBack = false;
        _knockbackCoroutine = null;
    }

    private void FixedUpdate()
    {
        PreventFloorTunneling();

        if (_rb != null && _rb.linearVelocity.y < -_maxFallSpeed)
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, -_maxFallSpeed);

        if (!_isKnockedBack && !_isDashing)
        {
            _rb.linearVelocity =
                new Vector2(_moveX * _speed,
                    _rb.linearVelocity.y);
        }

        UpdateAnimation();

        if (_moveX < 0)
            transform.rotation = Quaternion.Euler(0, 180, 0);
        else if (_moveX > 0)
            transform.rotation = Quaternion.Euler(0, 0, 0);

        if (_rb != null)
            _previousBodyPosition = _rb.position;
    }

    private void PreventFloorTunneling()
    {
        if (_rb == null || _bodyCollider == null || !_bodyCollider.enabled)
            return;

        if (_rb.linearVelocity.y > 0.01f)
            return;

        if (!_hasPreviousBodyPosition)
        {
            _previousBodyPosition = _rb.position;
            _hasPreviousBodyPosition = true;
            return;
        }

        Bounds bounds = _bodyCollider.bounds;
        float bottomOffset = _rb.position.y - bounds.min.y;
        float previousBottom = _previousBodyPosition.y - bottomOffset;
        float currentBottom = _rb.position.y - bottomOffset;
        float downwardTravel = previousBottom - currentBottom;

        if (downwardTravel <= 0.001f)
            return;

        Vector2 rayOrigin = new Vector2(bounds.center.x, previousBottom + 0.05f);
        RaycastHit2D[] hits = Physics2D.RaycastAll(rayOrigin, Vector2.down, downwardTravel + 0.12f);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null || hit.collider.isTrigger || hit.collider.attachedRigidbody == _rb)
                continue;

            if (hit.normal.y < 0.5f || currentBottom > hit.point.y + 0.03f)
                continue;

            float correction = hit.point.y - currentBottom + 0.02f;
            _rb.position += Vector2.up * correction;
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
            Physics2D.SyncTransforms();
            break;
        }
    }

    private void UpdateAnimation()
    {
        if (_anim == null)
            return;

        bool shouldRun = Mathf.Abs(_moveX) > 0.1f;
        _anim.SetBool(RunHash, shouldRun);
    }

    public void SetMovementLocked(bool isLocked)
    {
        _isMovementLocked = isLocked;

        if (!isLocked)
            return;

        _moveX = 0f;

        if (_rb != null)
            _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);

        if (_anim != null)
            _anim.SetBool(RunHash, false);
    }
}



