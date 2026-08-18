using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Detection")]
    [SerializeField] private bool startDormant = true;
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private LayerMask playerLayerMask;

    [Header("Movement")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private bool facesRightByDefault = true;

    [Header("Health")]
    [SerializeField] private int maxHealth = 5;

    [Header("Contact")]
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float contactKnockbackForce = 8f;
    [SerializeField] private float contactKnockbackDuration = 0.2f;
    [SerializeField] private float contactDelay = 0.5f;

    [Header("Hit")]
    [SerializeField] private float invincibleTime = 0.25f;

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float knockbackDuration = 0.15f;
    
    [Header("Hit Effect")]
    [SerializeField] private float hitShakeStrength = 0.2f;
    [SerializeField] private float hitPunchScale = 0.2f;

    private SpriteRenderer _spriteRenderer;
    private Vector3 _defaultScale;
    private Sequence _hitSequence;

    private Transform player;
    private Rigidbody2D _rb;
    private Collider2D[] _colliders;
    private Animator _animator;
    
    private static readonly int RunHash = Animator.StringToHash("Run");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int DeadHash = Animator.StringToHash("Dead");

    private int _currentHealth;
    private float _lastContactTime;

    private bool _isActive;
    private bool _isInvincible;
    private bool _isKnockedBack;
    private bool _isDead;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _colliders = GetComponentsInChildren<Collider2D>();
        _animator = GetComponentInChildren<Animator>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        _defaultScale = transform.localScale;
    }

    private void OnEnable()
    {
        FindPlayer();

        _currentHealth = maxHealth;
        _lastContactTime = -contactDelay;

        _isInvincible = false;
        _isKnockedBack = false;
        _isDead = false;

        SetActiveState(!startDormant);
    }

    private void Update()
    {
        if (_isDead)
            return;
        
        if (_animator != null)
        {
            _animator.SetBool(
                RunHash,
                _isActive && !_isKnockedBack);
        }
            
        if (player == null)
            FindPlayer();

        if (player == null)
            return;

        if (!_isActive)
        {
            DetectPlayer();
            return;
        }

        if (_isKnockedBack)
            return;

        FacePlayer();
        transform.position = Vector2.MoveTowards( transform.position, player.position, speed * Time.deltaTime);
    }

    public void TakeDamage(int damage, Vector2 hitPoint)
    {
        if (damage <= 0 || _isInvincible || _currentHealth <= 0 || _isDead)
            return;

        _currentHealth -= damage;
        Vector2 knockbackDir = ((Vector2)transform.position - hitPoint).normalized;

        if (_rb != null)
        {
            _rb.linearVelocity = Vector2.zero;
            _rb.AddForce(knockbackDir * knockbackForce, ForceMode2D.Impulse);
        }

        if (_animator != null)
            _animator.SetTrigger(HitHash);

        PlayHitEffect();
        GameAudio.PlayMaceHit();

        if (_currentHealth <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(HitRoutine());
    }

    private IEnumerator HitRoutine()
    {
        _isInvincible = true;
        _isKnockedBack = true;

        yield return new WaitForSeconds(knockbackDuration);

        _isKnockedBack = false;

        yield return new WaitForSeconds(invincibleTime);

        _isInvincible = false;
    }

    private void Die()
    {
        _isDead = true;
        SetActiveState(false);

        if (_rb != null)
            _rb.linearVelocity = Vector2.zero;

        if (_animator != null)
            _animator.SetBool(RunHash, false);

        if (_animator != null)
            _animator.SetTrigger(DeadHash);

        StartCoroutine(DeathRoutine());
    }
    private IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(0.5f);

        gameObject.SetActive(false);
    }

    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    private void FacePlayer()
    {
        if (_spriteRenderer == null || player == null)
            return;

        bool playerIsLeft = player.position.x < transform.position.x;
        _spriteRenderer.flipX = facesRightByDefault ? playerIsLeft : !playerIsLeft;
    }

    private void DetectPlayer()
    {
        if (playerLayerMask.value != 0)
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRadius, playerLayerMask);

            if (hit != null && hit.GetComponentInParent<PlayerHealth>() != null)
            {
                ActivateEnemy();
            }

            return;
        }
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<PlayerHealth>() != null)
            {
                ActivateEnemy();
                return;
            }
        }
    }

    private void ActivateEnemy()
    {
        SetActiveState(true);
    }

    private void SetActiveState(bool isActive)
    {
        _isActive = isActive;

        foreach (Collider2D enemyCollider in _colliders)
            enemyCollider.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHitPlayer(other.gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryHitPlayer(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryHitPlayer(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryHitPlayer(collision.gameObject);
    }

    private void TryHitPlayer(GameObject target)
    {
        if (!_isActive)
            return;

        if (Time.time - _lastContactTime < contactDelay)
            return;

        if (IsWeaponObject(target))
            return;

        PlayerHealth playerHealth = target.GetComponentInParent<PlayerHealth>();
        PlayerMovement playerMovement = target.GetComponentInParent<PlayerMovement>();

        if (playerHealth == null && playerMovement == null)
            return;

        _lastContactTime = Time.time;

        if (playerHealth != null)
            playerHealth.TakeDamage(contactDamage, transform.position);

        if (playerMovement != null)
            playerMovement.ApplyKnockback(transform.position, contactKnockbackForce, contactKnockbackDuration);
    }

    private bool IsWeaponObject(GameObject target)
    {
        return target.GetComponentInParent<Mace>() != null || target.GetComponentInParent<Weapon>() != null;
    }
    private void PlayHitEffect()
    {
        _hitSequence?.Kill();
        transform.localScale = _defaultScale;

        _hitSequence = DOTween.Sequence();
        _hitSequence.Join(transform.DOShakePosition(0.15f, hitShakeStrength, 10, 90f, false, true));
        _hitSequence.Join(transform.DOPunchScale(Vector3.one * hitPunchScale, 0.18f, 5, 0.5f));

        if (_spriteRenderer != null)
        {
            Color defaultColor = _spriteRenderer.color;
            _hitSequence.Join(_spriteRenderer.DOColor(Color.white, 0.04f).SetLoops(4, LoopType.Yoyo));
            _hitSequence.OnComplete(() => _spriteRenderer.color = defaultColor);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}




