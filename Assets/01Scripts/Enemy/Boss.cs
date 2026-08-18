using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class Boss : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 50;

    [Header("Detection")]
    [SerializeField] private float detectionRadius = 15f;
    [SerializeField] private LayerMask playerLayerMask;

    [Header("Facing")]
    [SerializeField] private Transform facingRoot;
    [SerializeField] private bool facesRightByDefault = true;
    [SerializeField] private bool facePlayer = true;
    [SerializeField] private bool useScaleFlip = true;

    [Header("Move")]
    [SerializeField] private bool chasePlayer = true;
    [SerializeField] private float chaseSpeed = 1.5f;
    [SerializeField] private float stopDistance = 2f;

    [Header("Contact")]
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float contactDelay = 0.5f;
    [SerializeField] private float contactKnockbackForce = 10f;
    [SerializeField] private float contactKnockbackDuration = 0.2f;

    [Header("Shield Physics")]
    [SerializeField] private bool ignorePlayerPhysicsWithShield = true;
    [SerializeField] private float shieldPlayerTouchDistance = 0.05f;

    [Header("Hit")]
    [SerializeField] private float invincibleTime = 0.3f;
    [SerializeField] private float hitPunchScale = 0.15f;
    [SerializeField] private float deathDelay = 0.5f;

    [Header("Patterns")]
    [SerializeField] private float minPatternDelay = 1.5f;
    [SerializeField] private float maxPatternDelay = 4f;
    [SerializeField] private float patternRestTime = 1.5f;
    [SerializeField] private bool preventSamePatternRepeat = true;
    [SerializeField] private UnityEvent[] patterns;

    [Header("Attack Warning")]
    [SerializeField] private float attackWarningTime = 0.4f;
    [SerializeField] private Color attackWarningColor = new Color(1f, 0.15f, 0.08f, 0.35f);

    [Header("Dash Pattern")]
    [SerializeField] private Vector2 dashDetectionSize = new Vector2(14f, 5f);
    [SerializeField] private float dashDetectionOffset = 5f;
    [SerializeField] private int dashDamage = 1;
    [SerializeField] private float dashDistance = 12f;
    [SerializeField] private float dashDuration = 0.45f;
    [SerializeField] private Vector2 dashHitSize = new Vector2(3f, 2.5f);
    [SerializeField] private float dashKnockbackForce = 12f;
    [SerializeField] private float dashKnockbackDuration = 0.2f;
    [SerializeField] private float dashRecoveryTime = 0.4f;

    [Header("Shield Push Pattern")]
    [SerializeField] private Transform shieldTransform;
    [SerializeField] private int shieldPushDamage = 1;
    [SerializeField] private Vector2 shieldPushSize = new Vector2(3f, 2f);
    [SerializeField] private float shieldPushOffset = 2f;
    [SerializeField] private float shieldMoveDistance = 5f;
    [SerializeField] private float shieldMoveYOffset = 1.5f;
    [SerializeField] private float shieldMoveTime = 0.22f;
    [SerializeField] private float shieldPushKnockbackForce = 12f;
    [SerializeField] private float shieldPushKnockbackDuration = 0.2f;
    [SerializeField] private float shieldPushRecoveryTime = 0.5f;

    [Header("Shield Throw Pattern")]
    [SerializeField] private Vector2 shieldThrowDetectionSize = new Vector2(12f, 4f);
    [SerializeField] private float shieldThrowDetectionOffset = 2f;
    [SerializeField] private int shieldThrowDamage = 1;
    [SerializeField] private float shieldThrowDistance = 10f;
    [SerializeField] private float shieldThrowYOffset = 1.5f;
    [SerializeField] private float shieldThrowOutTime = 0.45f;
    [SerializeField] private float shieldThrowReturnTime = 0.45f;
    [SerializeField] private float shieldThrowSpinSpeed = 720f;
    [SerializeField] private float shieldThrowKnockbackForce = 10f;
    [SerializeField] private float shieldThrowKnockbackDuration = 0.2f;
    [SerializeField] private float shieldThrowRecoveryTime = 0.6f;

    [Header("Shield Shine Pattern")]
    [SerializeField] private Vector2 shieldShineDetectionSize = new Vector2(6f, 3f);
    [SerializeField] private float shieldShineDetectionOffset = 1.5f;
    [SerializeField] private float shieldShineTiltAngle = 45f;
    [SerializeField] private float shieldShineTime = 0.25f;
    [SerializeField] private Color shieldShineColor = new Color(1f, 0.95f, 0.45f, 1f);
    [SerializeField] private float shieldShineAuraDuration = 3f;
    [SerializeField] private float shieldShineAuraScale = 1.25f;
    [SerializeField] private float shieldShineAuraAlpha = 0.45f;
    [SerializeField] private int shieldCounterDamage = 1;
    [SerializeField] private float shieldCounterKnockbackForce = 14f;
    [SerializeField] private float shieldCounterKnockbackDuration = 0.25f;
    [SerializeField] private float shieldCounterDelay = 0.5f;
    [SerializeField] private float shieldCounterBlockDistance = 1.2f;
    [SerializeField] private float shieldShineRecoveryTime = 0.4f;

    [Header("Jump Slam Pattern")]
    [SerializeField] private Vector2 jumpSlamDetectionSize = new Vector2(10f, 5f);
    [SerializeField] private int jumpSlamDamage = 1;
    [SerializeField] private float jumpSlamDistance = 4f;
    [SerializeField] private float jumpSlamHeight = 3f;
    [SerializeField] private float jumpSlamDuration = 0.55f;
    [SerializeField] private float jumpSlamRadius = 2.2f;
    [SerializeField] private float jumpSlamKnockbackForce = 13f;
    [SerializeField] private float jumpSlamKnockbackDuration = 0.25f;
    [SerializeField] private float jumpSlamRecoveryTime = 0.45f;

    [Header("Ground Wave Pattern")]
    [SerializeField] private int groundWaveDamage = 1;
    [SerializeField] private int groundWaveCount = 3;
    [SerializeField] private Vector2 groundWaveSize = new Vector2(2.5f, 1.4f);
    [SerializeField] private float groundWaveSpacing = 2.2f;
    [SerializeField] private float groundWaveStartOffset = 2f;
    [SerializeField] private float groundWaveWarningTime = 0.45f;
    [SerializeField] private float groundWaveInterval = 0.12f;
    [SerializeField] private Color groundWaveWarningColor = new Color(1f, 0.2f, 0.1f, 0.35f);
    [SerializeField] private float groundWaveKnockbackForce = 11f;
    [SerializeField] private float groundWaveKnockbackDuration = 0.2f;
    [SerializeField] private float groundWaveRecoveryTime = 0.35f;

    private int _currentHealth;
    private int _lastPatternIndex = -1;
    private bool _isDead;
    private bool _isInvincible;
    private bool _isBattleStarted;
    private bool _isUsingPattern;
    private bool _isRestingAfterPattern;
    private bool _isShieldDamageActive;
    private int _activeShieldDamage;
    private float _activeShieldKnockbackForce;
    private float _activeShieldKnockbackDuration;
    private float _lastContactTime;
    private float _suppressContactDamageUntil;
    private Transform _player;
    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
    private SpriteRenderer[] _spriteRenderers;
    private SpriteRenderer _shieldSpriteRenderer;
    private Collider2D[] _bossColliders;
    private Collider2D[] _shieldColliders;
    private Color _defaultColor;
    private Color _defaultShieldColor;
    private Vector3 _defaultScale;
    private Vector3 _defaultFacingScale;
    private Vector3 _defaultShieldLocalPosition;
    private Vector3 _defaultShieldWorldOffset;
    private Quaternion _defaultShieldLocalRotation;
    private Vector2 _facingDirection = Vector2.right;
    private bool _runtimeFacesRightByDefault;
    private bool _hasHitPlayerWithShieldPush;
    private bool _hasHitPlayerWithShieldThrow;
    private bool _isShieldCounterActive;
    private float _lastShieldCounterTime = -999f;
    private Coroutine _shieldCounterCoroutine;
    private GameObject _shieldShineAuraObject;
    private Sprite _warningBoxSprite;
    private Sequence _hitSequence;
    private Coroutine _patternCoroutine;

    private void Awake()
    {
        if (shieldTransform == null)
            shieldTransform = FindChildByName(transform, "Shield");

        if (facingRoot == null || facingRoot == shieldTransform || facingRoot.name.Contains("Shield"))
            facingRoot = transform;

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        _shieldSpriteRenderer = shieldTransform != null ? shieldTransform.GetComponentInChildren<SpriteRenderer>() : null;
        _bossColliders = GetComponentsInChildren<Collider2D>();
        _shieldColliders = shieldTransform != null ? shieldTransform.GetComponentsInChildren<Collider2D>() : new Collider2D[0];
        _rigidbody = GetComponent<Rigidbody2D>();
        _defaultScale = transform.localScale;
        _defaultFacingScale = facingRoot.localScale;
        _defaultShieldLocalPosition = shieldTransform != null ? shieldTransform.localPosition : Vector3.zero;
        _defaultShieldWorldOffset = shieldTransform != null ? shieldTransform.position - transform.position : Vector3.zero;
        _defaultShieldLocalRotation = shieldTransform != null ? shieldTransform.localRotation : Quaternion.identity;
        _runtimeFacesRightByDefault = facesRightByDefault;
        _facingDirection = _runtimeFacesRightByDefault ? Vector2.right : Vector2.left;

        if (_spriteRenderer != null)
            _defaultColor = _spriteRenderer.color;

        if (_shieldSpriteRenderer != null)
            _defaultShieldColor = _shieldSpriteRenderer.color;
    }

    private void OnEnable()
    {
        _currentHealth = maxHealth;
        _isDead = false;
        _isInvincible = false;
        _isBattleStarted = false;
        _isUsingPattern = false;
        _isRestingAfterPattern = false;
        SetShieldDamageActive(false, 0, 0f, 0f);
        _isShieldCounterActive = false;
        _lastPatternIndex = -1;
        _lastContactTime = -contactDelay;
        _lastShieldCounterTime = -shieldCounterDelay;

        PublishHealth(true, false);
        RestoreVisual();
    }

    private void OnDisable()
    {
        SetShieldPlayerCollisionIgnored(false);
    }

    private void Update()
    {
        if (_isDead)
            return;

        FindPlayerIfNeeded();
        SetShieldPlayerCollisionIgnored(true);

        if (facePlayer)
            FacePlayer();

        if (!_isBattleStarted)
            DetectPlayer();
        else
            MoveTowardPlayer();

        if (!_isUsingPattern)
            PlaceShield(GetFacingDirection().x >= 0f);

        TryShieldContactDamagePlayer();
    }

    public void TakeDamage(int damage, Vector2 hitPoint)
    {
        if (damage <= 0 || _isDead || _isInvincible)
            return;

        if (!_isBattleStarted)
            StartBattle();

        if (_isShieldCounterActive)
        {
            if (TryShieldCounterAttack(hitPoint))
                EndShieldCounterWindow(true);

            return;
        }

        _suppressContactDamageUntil = Time.time + 0.2f;
        _currentHealth = Mathf.Max(_currentHealth - damage, 0);
        PublishHealth(false, true);
        PlayHitEffect();

        if (_currentHealth <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(InvincibleRoutine());
    }

    private IEnumerator InvincibleRoutine()
    {
        _isInvincible = true;
        yield return new WaitForSeconds(invincibleTime);
        _isInvincible = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHitPlayer(other.gameObject, null, other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryHitPlayer(other.gameObject, null, other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryHitPlayer(collision.gameObject, collision.collider, collision.otherCollider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryHitPlayer(collision.gameObject, collision.collider, collision.otherCollider);
    }

    private void TryHitPlayer(GameObject target, Collider2D bossCollider, Collider2D otherCollider)
    {
        if (_isDead || Time.time < _suppressContactDamageUntil || Time.time - _lastContactTime < contactDelay)
            return;

        if (IsWeaponObject(target) || IsWeaponCollider(bossCollider) || IsWeaponCollider(otherCollider))
            return;

        if (IsShieldCollider(bossCollider) || IsShieldCollider(otherCollider))
        {
            if (_isShieldDamageActive)
                DamagePlayer(target, _activeShieldDamage, _activeShieldKnockbackForce, _activeShieldKnockbackDuration);
            else
                DamagePlayer(target, contactDamage, contactKnockbackForce, contactKnockbackDuration);

            return;
        }

        DamagePlayer(target, contactDamage, contactKnockbackForce, contactKnockbackDuration);
    }

    private void DamagePlayer(GameObject target, int damage, float knockbackForce, float knockbackDuration)
    {
        PlayerHealth playerHealth = target.GetComponentInParent<PlayerHealth>();
        PlayerMovement playerMovement = target.GetComponentInParent<PlayerMovement>();

        if (playerHealth == null && playerMovement == null)
            return;

        _lastContactTime = Time.time;

        if (playerHealth != null)
            playerHealth.TakeDamage(damage, transform.position);

        if (playerMovement != null)
            playerMovement.ApplyKnockback(transform.position, knockbackForce, knockbackDuration);
    }

    private void TryShieldContactDamagePlayer()
    {
        if (!ignorePlayerPhysicsWithShield || shieldTransform == null || _player == null || Time.time - _lastContactTime < contactDelay)
            return;

        Collider2D[] playerColliders = _player.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D shieldCollider in _shieldColliders)
        {
            if (shieldCollider == null || !shieldCollider.enabled)
                continue;

            foreach (Collider2D playerCollider in playerColliders)
            {
                if (playerCollider == null || !playerCollider.enabled)
                    continue;

                if (IsWeaponCollider(playerCollider))
                    continue;

                ColliderDistance2D distance = shieldCollider.Distance(playerCollider);
                if (!distance.isOverlapped && distance.distance > shieldPlayerTouchDistance)
                    continue;

                DamagePlayer(_player.gameObject, contactDamage, contactKnockbackForce, contactKnockbackDuration);
                return;
            }
        }
    }

    private void SetShieldPlayerCollisionIgnored(bool isIgnored)
    {
        if (!ignorePlayerPhysicsWithShield || _player == null || _shieldColliders == null)
            return;

        Collider2D[] playerColliders = _player.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D shieldCollider in _shieldColliders)
        {
            if (shieldCollider == null)
                continue;

            foreach (Collider2D playerCollider in playerColliders)
            {
                if (playerCollider != null && !IsWeaponCollider(playerCollider))
                    Physics2D.IgnoreCollision(shieldCollider, playerCollider, isIgnored);
            }
        }
    }

    private bool IsWeaponObject(GameObject target)
    {
        if (target == null)
            return false;

        if (target.GetComponentInParent<Mace>() != null || target.GetComponentInParent<Weapon>() != null)
            return true;

        return target.CompareTag("Weapon") && target.GetComponentInParent<PlayerHealth>() == null;
    }

    private bool IsWeaponCollider(Collider2D target)
    {
        if (target == null)
            return false;

        return target.GetComponentInParent<Mace>() != null
               || target.GetComponentInParent<Weapon>() != null
               || target.CompareTag("Weapon");
    }

    private bool IsShieldCollider(Collider2D target)
    {
        if (target == null)
            return false;

        Transform current = target.transform;

        while (current != null)
        {
            if (current == shieldTransform || current.name.Contains("Shield"))
                return true;

            current = current.parent;
        }

        return false;
    }

    private bool IsWeaponTouchingShield(GameObject weaponObject)
    {
        if (weaponObject == null || _shieldColliders == null || _shieldColliders.Length == 0)
            return false;

        Collider2D[] weaponColliders = weaponObject.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D weaponCollider in weaponColliders)
        {
            if (weaponCollider == null)
                continue;

            foreach (Collider2D shieldCollider in _shieldColliders)
            {
                if (shieldCollider == null)
                    continue;

                if (weaponCollider.IsTouching(shieldCollider))
                    return true;

                ColliderDistance2D distance = weaponCollider.Distance(shieldCollider);
                if (distance.isOverlapped || distance.distance <= shieldCounterBlockDistance)
                    return true;
            }
        }

        return false;
    }

    private bool IsPointNearShield(Vector2 point)
    {
        if (_shieldColliders == null || _shieldColliders.Length == 0)
            return false;

        foreach (Collider2D shieldCollider in _shieldColliders)
        {
            if (shieldCollider == null)
                continue;

            Vector2 closestPoint = shieldCollider.ClosestPoint(point);
            if (Vector2.Distance(point, closestPoint) <= shieldCounterBlockDistance)
                return true;
        }

        return false;
    }

    private void DetectPlayer()
    {
        if (playerLayerMask.value != 0)
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRadius, playerLayerMask);

            if (hit != null && hit.GetComponentInParent<PlayerHealth>() != null)
            {
                _player = hit.GetComponentInParent<PlayerHealth>().transform;
                StartBattle();
            }

            return;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<PlayerHealth>() != null)
            {
                _player = hit.GetComponentInParent<PlayerHealth>().transform;
                StartBattle();
                return;
            }
        }
    }

    private void StartBattle()
    {
        _isBattleStarted = true;

        PublishHealth(true, true);

        if (_patternCoroutine != null)
            StopCoroutine(_patternCoroutine);

        _patternCoroutine = StartCoroutine(PatternRoutine());
    }

    private void MoveTowardPlayer()
    {
        if (!chasePlayer || _player == null || _isUsingPattern || _isRestingAfterPattern)
            return;

        float xDistance = _player.position.x - transform.position.x;
        if (Mathf.Abs(xDistance) <= stopDistance)
            return;

        Vector2 targetPosition = new Vector2(_player.position.x, transform.position.y);
        Vector2 nextPosition = Vector2.MoveTowards(transform.position, targetPosition, chaseSpeed * Time.deltaTime);

        if (_rigidbody != null)
            _rigidbody.MovePosition(nextPosition);
        else
            transform.position = nextPosition;
    }

    private void PublishHealth(bool instant, bool isVisible)
    {
        EventBus.Publish(new OnBossHealthChangeEvent(_currentHealth, maxHealth, instant, isVisible));
    }

    private IEnumerator PatternRoutine()
    {
        while (!_isDead)
        {
            float delay = Random.Range(minPatternDelay, maxPatternDelay);
            yield return new WaitForSeconds(delay);

            UseRandomPattern();

            while (_isUsingPattern && !_isDead)
                yield return null;

            if (!_isDead && patternRestTime > 0f)
            {
                _isRestingAfterPattern = true;
                yield return new WaitForSeconds(patternRestTime);
                _isRestingAfterPattern = false;
            }
        }
    }

    private void UseRandomPattern()
    {
        if (_isUsingPattern || _isRestingAfterPattern)
            return;

        if (patterns != null && patterns.Length > 0)
        {
            int patternIndex = GetRandomPatternIndex(patterns.Length);
            _lastPatternIndex = patternIndex;
            patterns[patternIndex]?.Invoke();
            return;
        }

        int defaultPatternIndex = GetRandomDefaultPatternIndex();
        if (defaultPatternIndex < 0)
            return;

        _lastPatternIndex = defaultPatternIndex;

        if (defaultPatternIndex == 0)
            DashAtPlayer();
        else if (defaultPatternIndex == 1)
            JumpSlam();
        else if (defaultPatternIndex == 2)
            GroundWave();
        else
            ShieldShine();
    }

    private int GetRandomPatternIndex(int patternCount)
    {
        if (patternCount <= 1 || !preventSamePatternRepeat)
            return Random.Range(0, patternCount);

        int patternIndex;

        do
        {
            patternIndex = Random.Range(0, patternCount);
        }
        while (patternIndex == _lastPatternIndex);

        return patternIndex;
    }

    private int GetRandomDefaultPatternIndex()
    {
        List<int> availablePatterns = new List<int>();

        if (IsPlayerInDashRange())
            availablePatterns.Add(0);

        if (IsPlayerInJumpSlamRange())
            availablePatterns.Add(1);

        if (IsPlayerInGroundWaveRange())
            availablePatterns.Add(2);

        if (IsPlayerInShieldShineRange())
            availablePatterns.Add(3);

        if (availablePatterns.Count == 0)
            return -1;

        if (availablePatterns.Count == 1)
            return availablePatterns[0];

        if (!preventSamePatternRepeat)
            return availablePatterns[Random.Range(0, availablePatterns.Count)];

        availablePatterns.Remove(_lastPatternIndex);

        if (availablePatterns.Count == 0)
            return _lastPatternIndex;

        return availablePatterns[Random.Range(0, availablePatterns.Count)];
    }

    public void DashAtPlayer()
    {
        if (_isDead || _isUsingPattern)
            return;

        StartCoroutine(DashAtPlayerRoutine());
    }

    public void ShieldPush()
    {
        if (_isDead || _isUsingPattern)
            return;

        StartCoroutine(GroundWaveRoutine());
    }

    public void ShieldThrow()
    {
        if (_isDead || _isUsingPattern)
            return;

        StartCoroutine(JumpSlamRoutine());
    }

    public void ShieldShine()
    {
        if (_isDead || _isUsingPattern)
            return;

        StartCoroutine(ShieldShineRoutine());
    }

    public void JumpSlam()
    {
        if (_isDead || _isUsingPattern)
            return;

        StartCoroutine(JumpSlamRoutine());
    }

    public void GroundWave()
    {
        if (_isDead || _isUsingPattern)
            return;

        StartCoroutine(GroundWaveRoutine());
    }

    private IEnumerator DashAtPlayerRoutine()
    {
        _isUsingPattern = true;
        FindPlayerIfNeeded();

        if (_player != null && IsPlayerInDashRange())
        {
            Vector2 direction = GetFacingDirection();
            yield return ShowWarningBox(GetForwardBoxCenter(direction, new Vector2(dashDistance, dashHitSize.y), 0f), new Vector2(dashDistance, dashHitSize.y), attackWarningColor, attackWarningTime);
            yield return DashThroughPlayer(direction);
        }

        yield return new WaitForSeconds(dashRecoveryTime);
        _isUsingPattern = false;
    }

    private IEnumerator DashThroughPlayer(Vector2 direction)
    {
        SetPlayerCollisionIgnored(true);

        bool hasHitPlayer = false;
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + (Vector3)(direction * dashDistance);
        float elapsed = 0f;

        while (elapsed < dashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / dashDuration);
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);

            if (!hasHitPlayer && TryDashDamagePlayer())
                hasHitPlayer = true;

            yield return null;
        }

        transform.position = targetPosition;
        SetPlayerCollisionIgnored(false);
    }

    private bool TryDashDamagePlayer()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, dashHitSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (IsWeaponObject(hit.gameObject))
                continue;

            PlayerHealth playerHealth = hit.GetComponentInParent<PlayerHealth>();
            PlayerMovement playerMovement = hit.GetComponentInParent<PlayerMovement>();

            if (playerHealth == null && playerMovement == null)
                continue;

            if (playerHealth != null)
                playerHealth.TakeDamage(dashDamage, transform.position);

            if (playerMovement != null)
                playerMovement.ApplyKnockback(transform.position, dashKnockbackForce, dashKnockbackDuration);

            return true;
        }

        return false;
    }

    private void SetPlayerCollisionIgnored(bool isIgnored)
    {
        if (_player == null || _bossColliders == null)
            return;

        Collider2D[] playerColliders = _player.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D bossCollider in _bossColliders)
        {
            if (bossCollider == null)
                continue;

            foreach (Collider2D playerCollider in playerColliders)
            {
                if (playerCollider != null)
                    Physics2D.IgnoreCollision(bossCollider, playerCollider, isIgnored);
            }
        }
    }

    private bool IsPlayerInDashRange()
    {
        if (_player == null)
            return false;

        Vector2 direction = GetFacingDirection();
        Vector2 center = GetForwardBoxCenter(direction, dashDetectionSize, dashDetectionOffset);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, dashDetectionSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<PlayerHealth>() != null)
                return true;
        }

        return false;
    }

    private Vector2 GetForwardBoxCenter(Vector2 direction, Vector2 size, float offset)
    {
        float forwardDistance = offset + size.x * 0.5f;
        return (Vector2)transform.position + direction * forwardDistance;
    }

    private bool IsPlayerInShieldRange()
    {
        if (_player == null)
            return false;

        Vector2 direction = GetFacingDirection();
        Vector2 center = GetShieldBoxCenter(direction, false);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, shieldPushSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<PlayerHealth>() != null)
                return true;
        }

        return false;
    }

    private bool IsPlayerInShieldThrowRange()
    {
        if (_player == null)
            return false;

        Vector2 direction = GetFacingDirection();
        Vector2 center = GetForwardBoxCenter(direction, shieldThrowDetectionSize, shieldThrowDetectionOffset);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, shieldThrowDetectionSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<PlayerHealth>() != null)
                return true;
        }

        return false;
    }

    private bool IsPlayerInShieldShineRange()
    {
        if (_player == null)
            return false;

        Vector2 direction = GetFacingDirection();
        Vector2 center = GetForwardBoxCenter(direction, shieldShineDetectionSize, shieldShineDetectionOffset);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, shieldShineDetectionSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<PlayerHealth>() != null)
                return true;
        }

        return false;
    }

    private bool IsPlayerInJumpSlamRange()
    {
        if (_player == null)
            return false;

        Vector2 direction = GetFacingDirection();
        Vector2 center = GetForwardBoxCenter(direction, jumpSlamDetectionSize, 0f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, jumpSlamDetectionSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<PlayerHealth>() != null)
                return true;
        }

        return false;
    }

    private bool IsPlayerInGroundWaveRange()
    {
        if (_player == null)
            return false;

        Vector2 direction = GetFacingDirection();
        Vector2 size = new Vector2(
            groundWaveStartOffset + groundWaveSpacing * Mathf.Max(groundWaveCount - 1, 0) + groundWaveSize.x,
            groundWaveSize.y);
        Vector2 center = GetForwardBoxCenter(direction, size, 0f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<PlayerHealth>() != null)
                return true;
        }

        return false;
    }

    private IEnumerator JumpSlamRoutine()
    {
        _isUsingPattern = true;
        FindPlayerIfNeeded();
        PlaceShield(GetFacingDirection().x >= 0f);

        Vector2 direction = GetFacingDirection();
        Vector3 startPosition = transform.position;
        float targetX = startPosition.x + direction.x * jumpSlamDistance;

        if (_player != null)
            targetX = Mathf.MoveTowards(startPosition.x, _player.position.x, jumpSlamDistance);

        Vector3 targetPosition = new Vector3(targetX, startPosition.y, startPosition.z);
        yield return ShowWarningBox(targetPosition, Vector2.one * jumpSlamRadius * 2f, attackWarningColor, attackWarningTime);
        float elapsed = 0f;

        while (elapsed < jumpSlamDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / jumpSlamDuration);
            Vector3 nextPosition = Vector3.Lerp(startPosition, targetPosition, t);
            nextPosition.y += Mathf.Sin(t * Mathf.PI) * jumpSlamHeight;

            if (_rigidbody != null)
                _rigidbody.MovePosition(nextPosition);
            else
                transform.position = nextPosition;

            PlaceShield(GetFacingDirection().x >= 0f);
            yield return null;
        }

        if (_rigidbody != null)
            _rigidbody.MovePosition(targetPosition);
        else
            transform.position = targetPosition;

        PlaceShield(GetFacingDirection().x >= 0f);
        DamagePlayersInCircle(transform.position, jumpSlamRadius, jumpSlamDamage, jumpSlamKnockbackForce, jumpSlamKnockbackDuration);

        yield return new WaitForSeconds(jumpSlamRecoveryTime);
        _isUsingPattern = false;
    }

    private IEnumerator GroundWaveRoutine()
    {
        _isUsingPattern = true;
        FindPlayerIfNeeded();
        PlaceShield(GetFacingDirection().x >= 0f);

        Vector2 direction = GetFacingDirection();

        for (int i = 0; i < groundWaveCount; i++)
        {
            Vector2 center = (Vector2)transform.position
                             + direction * (groundWaveStartOffset + groundWaveSpacing * i);
            yield return ShowWarningBox(center, groundWaveSize, groundWaveWarningColor, groundWaveWarningTime);

            DamagePlayersInBox(center, groundWaveSize, groundWaveDamage, groundWaveKnockbackForce, groundWaveKnockbackDuration);

            yield return new WaitForSeconds(groundWaveInterval);
        }

        yield return new WaitForSeconds(groundWaveRecoveryTime);
        _isUsingPattern = false;
    }

    private IEnumerator ShieldPushRoutine()
    {
        _isUsingPattern = true;
        FindPlayerIfNeeded();

        Vector2 direction = GetFacingDirection();

        _hasHitPlayerWithShieldPush = false;
        yield return ShowWarningBox(GetShieldBoxCenter(direction, true), shieldPushSize, attackWarningColor, attackWarningTime);
        SetShieldDamageActive(true, shieldPushDamage, shieldPushKnockbackForce, shieldPushKnockbackDuration);
        yield return MoveShield(direction, true);

        Vector2 center = GetShieldBoxCenter(direction, true);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, shieldPushSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (IsWeaponObject(hit.gameObject))
                continue;

            PlayerHealth playerHealth = hit.GetComponentInParent<PlayerHealth>();
            PlayerMovement playerMovement = hit.GetComponentInParent<PlayerMovement>();

            if (playerHealth == null && playerMovement == null)
                continue;

            if (_hasHitPlayerWithShieldPush)
                break;

            _hasHitPlayerWithShieldPush = true;
            _lastContactTime = Time.time;

            if (playerHealth != null)
                playerHealth.TakeDamage(shieldPushDamage, transform.position);

            if (playerMovement != null)
                playerMovement.ApplyKnockback(transform.position, shieldPushKnockbackForce, shieldPushKnockbackDuration);

            break;
        }

        yield return MoveShield(direction, false);
        SetShieldDamageActive(false, 0, 0f, 0f);

        yield return new WaitForSeconds(shieldPushRecoveryTime);
        _isUsingPattern = false;
    }

    private IEnumerator ShieldThrowRoutine()
    {
        _isUsingPattern = true;
        FindPlayerIfNeeded();

        if (shieldTransform == null || shieldTransform == transform)
        {
            _isUsingPattern = false;
            yield break;
        }

        Vector2 direction = GetFacingDirection();
        _hasHitPlayerWithShieldThrow = false;
        shieldTransform.DOKill();

        Vector3 startPosition = GetShieldHomePosition(direction);
        Quaternion startRotation = _defaultShieldLocalRotation;
        float localForward = direction.x >= 0f ? 1f : -1f;
        Vector3 targetPosition = startPosition + new Vector3(localForward * shieldThrowDistance, shieldThrowYOffset, 0f);

        shieldTransform.position = startPosition;
        yield return ShowWarningBox((startPosition + targetPosition) * 0.5f, new Vector2(shieldThrowDistance, shieldPushSize.y), attackWarningColor, attackWarningTime);

        shieldTransform.localRotation = startRotation * Quaternion.Euler(0f, 0f, 90f);

        SetShieldDamageActive(true, shieldThrowDamage, shieldThrowKnockbackForce, shieldThrowKnockbackDuration);
        yield return MoveThrownShield(startPosition, targetPosition, shieldThrowOutTime);
        yield return MoveThrownShield(targetPosition, startPosition, shieldThrowReturnTime);
        SetShieldDamageActive(false, 0, 0f, 0f);

        shieldTransform.position = startPosition;
        shieldTransform.localRotation = startRotation;
        RestoreShieldShine();

        yield return new WaitForSeconds(shieldThrowRecoveryTime);
        _isUsingPattern = false;
    }

    private IEnumerator ShieldShineRoutine()
    {
        _isUsingPattern = true;
        FindPlayerIfNeeded();

        if (shieldTransform == null || shieldTransform == transform)
        {
            _isUsingPattern = false;
            yield break;
        }

        Vector2 direction = GetFacingDirection();
        float localForward = direction.x >= 0f ? 1f : -1f;
        shieldTransform.DOKill();

        yield return ShineShield(_defaultShieldLocalRotation, localForward);
        SpawnShieldShineAura();

        float elapsed = 0f;
        while (elapsed < shieldShineAuraDuration && _isShieldCounterActive)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        shieldTransform.localRotation = _defaultShieldLocalRotation;
        RestoreShieldShine();

        yield return new WaitForSeconds(shieldShineRecoveryTime);
        _isUsingPattern = false;
    }

    private IEnumerator ShineShield(Quaternion startRotation, float localForward)
    {
        Sequence shineSequence = DOTween.Sequence();
        Quaternion tiltRotation = startRotation * Quaternion.Euler(0f, 0f, shieldShineTiltAngle * localForward);

        shineSequence.Join(shieldTransform.DOLocalRotateQuaternion(tiltRotation, shieldShineTime)
            .SetEase(Ease.OutBack));

        if (_shieldSpriteRenderer != null)
        {
            _shieldSpriteRenderer.DOKill();
            shineSequence.Join(_shieldSpriteRenderer.DOColor(shieldShineColor, shieldShineTime * 0.5f)
                .SetLoops(2, LoopType.Yoyo));
        }

        yield return shineSequence.WaitForCompletion();
    }

    private void SpawnShieldShineAura()
    {
        if (_spriteRenderer == null || _spriteRenderer.sprite == null)
            return;

        StartShieldCounterWindow();

        if (_shieldShineAuraObject != null)
            Destroy(_shieldShineAuraObject);

        GameObject auraObject = new GameObject("ShieldShineAura");
        _shieldShineAuraObject = auraObject;
        auraObject.transform.SetParent(_spriteRenderer.transform, false);
        auraObject.transform.localPosition = Vector3.zero;
        auraObject.transform.localRotation = Quaternion.identity;
        auraObject.transform.localScale = Vector3.one * shieldShineAuraScale;

        SpriteRenderer auraRenderer = auraObject.AddComponent<SpriteRenderer>();
        auraRenderer.sprite = _spriteRenderer.sprite;
        auraRenderer.flipX = _spriteRenderer.flipX;
        auraRenderer.sortingLayerID = _spriteRenderer.sortingLayerID;
        auraRenderer.sortingOrder = _spriteRenderer.sortingOrder - 1;
        auraRenderer.material = _spriteRenderer.material;
        auraRenderer.color = new Color(
            shieldShineColor.r,
            shieldShineColor.g,
            shieldShineColor.b,
            shieldShineAuraAlpha);

        auraRenderer.DOFade(0f, shieldShineAuraDuration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                if (_shieldShineAuraObject == auraObject)
                    _shieldShineAuraObject = null;

                Destroy(auraObject);
            });
    }

    private void StartShieldCounterWindow()
    {
        if (_shieldCounterCoroutine != null)
            StopCoroutine(_shieldCounterCoroutine);

        _shieldCounterCoroutine = StartCoroutine(ShieldCounterWindowRoutine());
    }

    private IEnumerator ShieldCounterWindowRoutine()
    {
        _isShieldCounterActive = true;
        yield return new WaitForSeconds(shieldShineAuraDuration);
        EndShieldCounterWindow(false);
        _shieldCounterCoroutine = null;
    }

    private bool TryShieldCounterAttack(Vector2 hitPoint)
    {
        if (!_isShieldCounterActive || Time.time - _lastShieldCounterTime < shieldCounterDelay)
            return false;

        FindPlayerIfNeeded();

        if (_player == null)
            return false;

        PlayerHealth playerHealth = _player.GetComponentInParent<PlayerHealth>();
        PlayerMovement playerMovement = _player.GetComponentInParent<PlayerMovement>();

        if (playerHealth == null && playerMovement == null)
            return false;

        _lastShieldCounterTime = Time.time;

        if (playerHealth != null)
            playerHealth.TakeDamage(shieldCounterDamage, transform.position);

        if (playerMovement != null)
            playerMovement.ApplyKnockback(transform.position, shieldCounterKnockbackForce, shieldCounterKnockbackDuration);

        return true;
    }

    private void EndShieldCounterWindow(bool stopRoutine)
    {
        _isShieldCounterActive = false;

        if (stopRoutine && _shieldCounterCoroutine != null)
        {
            StopCoroutine(_shieldCounterCoroutine);
            _shieldCounterCoroutine = null;
        }

        if (_shieldShineAuraObject != null)
        {
            _shieldShineAuraObject.transform.DOKill();
            Destroy(_shieldShineAuraObject);
            _shieldShineAuraObject = null;
        }
    }

    private void RestoreShieldShine()
    {
        if (_shieldSpriteRenderer == null)
            return;

        _shieldSpriteRenderer.DOKill();
        _shieldSpriteRenderer.color = _defaultShieldColor.a <= 0f ? Color.white : _defaultShieldColor;
    }

    private IEnumerator MoveThrownShield(Vector3 startPosition, Vector3 targetPosition, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            shieldTransform.position = Vector3.Lerp(startPosition, targetPosition, t);
            shieldTransform.Rotate(0f, 0f, shieldThrowSpinSpeed * Time.deltaTime, Space.Self);

            if (!_hasHitPlayerWithShieldThrow && TryShieldThrowDamagePlayer())
                _hasHitPlayerWithShieldThrow = true;

            yield return null;
        }

        shieldTransform.position = targetPosition;
    }

    private bool TryShieldThrowDamagePlayer()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(shieldTransform.position, shieldPushSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (IsWeaponObject(hit.gameObject))
                continue;

            PlayerHealth playerHealth = hit.GetComponentInParent<PlayerHealth>();
            PlayerMovement playerMovement = hit.GetComponentInParent<PlayerMovement>();

            if (playerHealth == null && playerMovement == null)
                continue;

            if (playerHealth != null)
                playerHealth.TakeDamage(shieldThrowDamage, transform.position);

            if (playerMovement != null)
                playerMovement.ApplyKnockback(transform.position, shieldThrowKnockbackForce, shieldThrowKnockbackDuration);

            return true;
        }

        return false;
    }

    private Vector2 GetShieldBoxCenter(Vector2 direction, bool includeMoveDistance)
    {
        float distance = shieldPushOffset;

        if (includeMoveDistance)
            distance += shieldMoveDistance;

        return (Vector2)transform.position + direction * distance;
    }

    private IEnumerator MoveShield(Vector2 direction, bool isForward)
    {
        if (shieldTransform == null || shieldTransform == transform)
            yield break;

        shieldTransform.DOKill();

        Vector3 homePosition = GetShieldHomePosition(direction);
        float localForward = GetFacingDirection().x >= 0f ? 1f : -1f;
        Vector3 moveOffset = new Vector3(localForward * shieldMoveDistance, shieldMoveYOffset, 0f);
        Vector3 startPosition = isForward ? homePosition : shieldTransform.position;
        Vector3 targetPosition = isForward ? homePosition + moveOffset : homePosition;

        shieldTransform.position = startPosition;

        Tween moveTween = shieldTransform.DOMove(targetPosition, shieldMoveTime)
            .SetEase(isForward ? Ease.OutQuad : Ease.InQuad);

        while (moveTween.IsActive() && moveTween.IsPlaying())
        {
            if (_isShieldDamageActive && !_hasHitPlayerWithShieldPush && TryShieldPushDamagePlayer())
                _hasHitPlayerWithShieldPush = true;

            yield return null;
        }

        yield return moveTween.WaitForCompletion();
    }

    private void SetShieldDamageActive(bool isActive, int damage, float knockbackForce, float knockbackDuration)
    {
        _isShieldDamageActive = isActive;
        _activeShieldDamage = damage;
        _activeShieldKnockbackForce = knockbackForce;
        _activeShieldKnockbackDuration = knockbackDuration;
    }

    private bool TryShieldPushDamagePlayer()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(shieldTransform.position, shieldPushSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (IsWeaponObject(hit.gameObject))
                continue;

            PlayerHealth playerHealth = hit.GetComponentInParent<PlayerHealth>();
            PlayerMovement playerMovement = hit.GetComponentInParent<PlayerMovement>();

            if (playerHealth == null && playerMovement == null)
                continue;

            _lastContactTime = Time.time;

            if (playerHealth != null)
                playerHealth.TakeDamage(shieldPushDamage, transform.position);

            if (playerMovement != null)
                playerMovement.ApplyKnockback(transform.position, shieldPushKnockbackForce, shieldPushKnockbackDuration);

            return true;
        }

        return false;
    }

    private bool DamagePlayersInCircle(Vector2 center, float radius, int damage, float knockbackForce, float knockbackDuration)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);
        return DamagePlayersInHits(hits, damage, knockbackForce, knockbackDuration);
    }

    private bool DamagePlayersInBox(Vector2 center, Vector2 size, int damage, float knockbackForce, float knockbackDuration)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f);
        return DamagePlayersInHits(hits, damage, knockbackForce, knockbackDuration);
    }

    private bool DamagePlayersInHits(Collider2D[] hits, int damage, float knockbackForce, float knockbackDuration)
    {
        foreach (Collider2D hit in hits)
        {
            if (hit == null || IsWeaponObject(hit.gameObject))
                continue;

            PlayerHealth playerHealth = hit.GetComponentInParent<PlayerHealth>();
            PlayerMovement playerMovement = hit.GetComponentInParent<PlayerMovement>();

            if (playerHealth == null && playerMovement == null)
                continue;

            if (playerHealth != null)
                playerHealth.TakeDamage(damage, transform.position);

            if (playerMovement != null)
                playerMovement.ApplyKnockback(transform.position, knockbackForce, knockbackDuration);

            return true;
        }

        return false;
    }

    private IEnumerator ShowWarningBox(Vector2 center, Vector2 size, Color color, float duration)
    {
        GameObject warning = CreateWarningBox(center, size, color, duration);
        yield return new WaitForSeconds(duration);

        if (warning != null)
            Destroy(warning);
    }

    private GameObject CreateWarningBox(Vector2 center, Vector2 size, Color color, float duration)
    {
        GameObject warning = new GameObject("BossAttackWarning");
        warning.transform.position = center;
        warning.transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer warningRenderer = warning.AddComponent<SpriteRenderer>();
        warningRenderer.sprite = CreateRuntimeSquareSprite();
        warningRenderer.color = color;

        if (_spriteRenderer != null)
        {
            warningRenderer.sortingLayerID = _spriteRenderer.sortingLayerID;
            warningRenderer.sortingOrder = _spriteRenderer.sortingOrder - 2;
        }

        warningRenderer.DOFade(Mathf.Clamp01(color.a * 1.6f), Mathf.Max(0.05f, duration * 0.5f))
            .SetLoops(2, LoopType.Yoyo);

        return warning;
    }

    private Sprite CreateRuntimeSquareSprite()
    {
        if (_warningBoxSprite != null)
            return _warningBoxSprite;

        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        _warningBoxSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return _warningBoxSprite;
    }

    private void FindPlayerIfNeeded()
    {
        if (_player != null && _player.gameObject.activeInHierarchy)
            return;

        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
            _player = playerObject.transform;
    }

    private Transform FindChildByName(Transform root, string childName)
    {
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == childName)
                return child;
        }

        return null;
    }

    private void FacePlayer()
    {
        if (_player == null || _spriteRenderer == null)
            return;

        bool playerIsLeft = _player.position.x < transform.position.x;
        bool faceRight = !playerIsLeft;
        _facingDirection = playerIsLeft ? Vector2.left : Vector2.right;

        facingRoot.localScale = _defaultFacingScale;
        facingRoot.rotation = Quaternion.identity;
        _spriteRenderer.flipX = facesRightByDefault ? playerIsLeft : !playerIsLeft;

        if (!_isUsingPattern)
            PlaceShield(faceRight);
    }

    private void FlipSprites(bool faceRight)
    {
        if (_spriteRenderers == null)
            return;

        bool flipX = faceRight != _runtimeFacesRightByDefault;

        foreach (SpriteRenderer renderer in _spriteRenderers)
        {
            if (renderer != null)
                renderer.flipX = flipX;
        }
    }

    private void PlaceShield(bool faceRight)
    {
        if (shieldTransform == null || shieldTransform == transform)
            return;

        Vector2 direction = faceRight ? Vector2.right : Vector2.left;
        shieldTransform.position = GetShieldHomePosition(direction);
    }

    private Vector3 GetShieldHomePosition(Vector2 direction)
    {
        float side = direction.x >= 0f ? 1f : -1f;
        float xDistance = Mathf.Abs(_defaultShieldWorldOffset.x);
        return transform.position + new Vector3(
            xDistance * side,
            _defaultShieldWorldOffset.y,
            _defaultShieldWorldOffset.z);
    }

    private Vector2 GetHorizontalDirectionToPlayer()
    {
        if (_player == null)
            return GetFacingDirection();

        return _player.position.x >= transform.position.x ? Vector2.right : Vector2.left;
    }

    private Vector2 GetFacingDirection()
    {
        return _facingDirection.x >= 0f ? Vector2.right : Vector2.left;
    }

    private void PlayHitEffect()
    {
        _hitSequence?.Kill();
        transform.DOKill();
        _spriteRenderer?.DOKill();

        _hitSequence = DOTween.Sequence();
        _hitSequence.Join(transform.DOPunchScale(Vector3.one * hitPunchScale, 0.15f, 4, 0.5f));

        if (_spriteRenderer != null)
        {
            _hitSequence.Join(_spriteRenderer.DOFade(0.35f, 0.08f)
                .SetLoops(2, LoopType.Yoyo));
        }
    }

    private void RestoreVisual()
    {
        transform.localScale = _defaultScale;

        if (_spriteRenderer != null)
            _spriteRenderer.color = _defaultColor.a <= 0f ? Color.white : _defaultColor;

        RestoreShieldShine();
    }

    private void Die()
    {
        _isDead = true;

        if (_patternCoroutine != null)
        {
            StopCoroutine(_patternCoroutine);
            _patternCoroutine = null;
        }

        EndShieldCounterWindow(true);

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(deathDelay);

        PublishHealth(true, false);
        gameObject.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Vector2 dashDirection = GetFacingDirection();

        Gizmos.color = Color.yellow;
        Vector2 dashCenter = GetForwardBoxCenter(dashDirection, dashDetectionSize, dashDetectionOffset);
        Gizmos.DrawWireCube(dashCenter, dashDetectionSize);

        Gizmos.color = Color.cyan;
        Vector2 direction = GetFacingDirection();
        Vector2 slamCenter = GetForwardBoxCenter(direction, jumpSlamDetectionSize, 0f);
        Gizmos.DrawWireCube(slamCenter, jumpSlamDetectionSize);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, jumpSlamRadius);

        Gizmos.color = Color.green;
        Vector2 waveRangeSize = new Vector2(
            groundWaveStartOffset + groundWaveSpacing * Mathf.Max(groundWaveCount - 1, 0) + groundWaveSize.x,
            groundWaveSize.y);
        Vector2 waveRangeCenter = GetForwardBoxCenter(direction, waveRangeSize, 0f);
        Gizmos.DrawWireCube(waveRangeCenter, waveRangeSize);

        Gizmos.color = Color.magenta;
        Vector2 shineCenter = GetForwardBoxCenter(direction, shieldShineDetectionSize, shieldShineDetectionOffset);
        Gizmos.DrawWireCube(shineCenter, shieldShineDetectionSize);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, dashHitSize);
    }
}


