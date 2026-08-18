using _01Scripts.Corelib;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    private static readonly int JumpHash = Animator.StringToHash("Jump");

    private Rigidbody2D _rb;
    private Animator _anim;
    private Collider2D _bodyCollider;

    [SerializeField] private PlayerInputSO _playerInputSO;
     
    [Header("Ground Check Settings")]
    [SerializeField] private Vector2 chk = new Vector2(0.5f, 0.2f);
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private Transform groundCheck;

   [Header("Jump Settings")]
    [SerializeField] private float jumpHoldForce = 0f;
    [SerializeField] private float jumpMaxPower = 17f;
    [SerializeField] private float maxJumpHoldTime = 0.025f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;

    private bool _isGround;
    private bool _isJumping;
    private bool _isJumpHolding;
    private bool _isJumpLocked;
    private float _jumpTimeCounter;
    private float _timer;

    private void OnEnable()
    {
        if (_playerInputSO != null)
            _playerInputSO.OnJumpKeyPressed.AddListener(HandleJumpPress);
    }

    private void HandleJumpPress(bool arg0)
    {
        if (_isJumpLocked)
            return;

        if (arg0)
            TryJump();
        else
            CutJump();
    }

    private void OnDisable()
    {
        if (_playerInputSO != null)
            _playerInputSO.OnJumpKeyPressed.RemoveListener(HandleJumpPress);
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        _bodyCollider = GetComponent<Collider2D>();
    }
    private void Start()
    {
        if (groundCheck == null)
        {
            groundCheck = transform.Find("Box");
        }
    }

    private void Update()
    {
        if (_isJumpLocked)
            return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            TryJump();

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame)
            CutJump();

        if (_isJumpHolding)
        {
            _jumpTimeCounter += Time.deltaTime;
            if (_jumpTimeCounter <= maxJumpHoldTime)
            {
                jumpHoldForce += jumpCutMultiplier;
            }
            else
                JumpChargingEnd();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if (groundCheck != null)
            Gizmos.DrawWireCube(GetGroundCheckPosition(), chk);
    }
    private void OverRab()
    {
        if (groundCheck == null)
        {
            _isGround = false;
            return;
        }

        Collider2D hit = null;
        Vector2 checkPosition = GetGroundCheckPosition();
        if (whatIsGround.value == 0)
        {
            Collider2D[] hits = Physics2D.OverlapBoxAll(checkPosition, chk, 0f);
            foreach (Collider2D collider in hits)
            {
                if (collider.attachedRigidbody != _rb)
                {
                    hit = collider;
                    break;
                }
            }
        }
        else
        {
            hit = Physics2D.OverlapBox(checkPosition, chk, 0f, whatIsGround);
        }

        _isGround = hit != null;

        if (_isGround)
            _isJumping = false;
    }

    private Vector2 GetGroundCheckPosition()
    {
        if (groundCheck != transform || _bodyCollider == null)
            return groundCheck.position;

        Bounds bounds = _bodyCollider.bounds;
        return new Vector2(bounds.center.x, bounds.min.y);
    }

    private void TryJump()
    {
        if (_isJumpLocked)
            return;

        OverRab();
        if (!_isGround || _rb == null)
            return;

        GameAudio.PlayJump();
        _isJumping = true;
        _isJumpHolding = false;
        _jumpTimeCounter = 0;
        jumpHoldForce = 0;
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpMaxPower);
    }

    private void CutJump()
    {
        if (_rb != null && _rb.linearVelocity.y > 0f)
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * jumpCutMultiplier);
    }

    public void SetJumpLocked(bool isLocked)
    {
        _isJumpLocked = isLocked;

        if (!isLocked)
            return;

        _isJumping = false;
        _isJumpHolding = false;
        _jumpTimeCounter = 0f;
    }

    private void JumpChargingEnd()
    {
        _isJumpHolding = false;
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpHoldForce);
    }

    private void FixedUpdate()
    {
        OverRab();

        if (_anim != null)
            _anim.SetBool(JumpHash, !_isGround);

        if (_isJumpHolding && _isJumping)
        {
            if (_jumpTimeCounter > 0)
            {
                _rb.AddForce(Vector2.up * jumpHoldForce, ForceMode2D.Force);
                _jumpTimeCounter -= Time.fixedDeltaTime;
            }
            else
            {
                _isJumpHolding = false;
            }
        }
    }
}

