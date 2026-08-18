using System.Collections;
using DG.Tweening;
using UnityEngine;

public class TrainingDummy : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private int touchDamage = 1;
    [SerializeField] private bool deactivateWhenDefeated = true;
    [SerializeField] private bool resetWhenDefeated = false;
    [SerializeField] private float resetDelay = 1f;

    [Header("Hit Feedback")]
    [SerializeField] private float invincibleTime = 0.5f;
    [SerializeField] private float hitScaleMultiplier = 0.75f;
    [SerializeField] private float punchScale = 0.25f;
    [SerializeField] private float shakeStrength = 0.15f;
    [SerializeField] private float knockbackForce = 2f;

    private int _currentHealth;
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rb;
    private Vector3 _defaultScale;
    private Coroutine _hitRoutine;
    private Sequence _hitSequence;
    private bool _isInvincible;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();
        _currentHealth = maxHealth;
        _defaultScale = transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsWeapon(other.gameObject))
            TakeDamage(touchDamage, other.transform.position);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsWeapon(collision.gameObject))
            TakeDamage(touchDamage, collision.transform.position);
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, transform.position);
    }

    public void TakeDamage(int damage, Vector2 hitPoint)
    {
        if (damage <= 0 || _currentHealth <= 0 || _isInvincible)
            return;

        _currentHealth = Mathf.Max(_currentHealth - damage, 0);

        ApplyKnockback(hitPoint);

        if (_currentHealth <= 0)
        {
            StartCoroutine(HandleDefeated());
            return;
        }

        if (_hitRoutine != null)
            StopCoroutine(_hitRoutine);
        _hitRoutine = StartCoroutine(HitRoutine());
    }

    private bool IsWeapon(GameObject target)
    {
        return target.GetComponentInParent<Weapon>() != null
               || target.GetComponentInParent<Mace>() != null;
    }

    private void ApplyKnockback(Vector2 hitPoint)
    {
        if (_rb == null || knockbackForce <= 0f)
            return;

        Vector2 direction = ((Vector2)transform.position - hitPoint).normalized;
        _rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
    }

    private IEnumerator HitRoutine()
    {
        _isInvincible = true;

        PlayHitTween();
        yield return new WaitForSeconds(invincibleTime);

        transform.localScale = _defaultScale;
        if (_spriteRenderer != null)
            _spriteRenderer.enabled = true;

        _isInvincible = false;
        _hitRoutine = null;
    }

    private IEnumerator HandleDefeated()
    {

        if (_hitRoutine != null)
        {
            StopCoroutine(_hitRoutine);
            _hitRoutine = null;
        }

        _hitSequence?.Kill();
        _hitSequence = null;

        _isInvincible = false;
        transform.localScale = _defaultScale;

        if (_spriteRenderer != null)
            _spriteRenderer.enabled = true;

        if (deactivateWhenDefeated)
        {
            gameObject.SetActive(false);
            yield break;
        }

        if (resetWhenDefeated)
        {
            yield return new WaitForSeconds(resetDelay);
            _currentHealth = maxHealth;
        }
    }

    private void PlayHitTween()
    {
        _hitSequence?.Kill();
        transform.DOKill();
        _spriteRenderer?.DOKill();

        _hitSequence = DOTween.Sequence();
        _hitSequence.Join(transform.DOShakePosition(invincibleTime, shakeStrength, 12, 90f, false, true));
        _hitSequence.Join(transform.DOPunchScale(Vector3.one * punchScale, 0.2f, 6, 0.5f));

        if (_spriteRenderer != null)
        {
            _hitSequence.Join(_spriteRenderer.DOFade(0.25f, invincibleTime * 0.15f).SetLoops(6, LoopType.Yoyo));
        }
    }
}

