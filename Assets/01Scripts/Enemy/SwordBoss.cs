using System.Collections;
using DG.Tweening;
using UnityEngine;

public class SwordBoss : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 35;
    [SerializeField] private float invincibleTime = 0.2f;
    [SerializeField] private float deathDelay = 0.5f;

    [Header("Detection")]
    [SerializeField] private float detectionRadius = 30f;
    [SerializeField] private LayerMask playerLayerMask;

    [Header("Orbit")]
    [SerializeField] private Vector3 orbitOffset = new Vector3(0f, 0.4f, 0f);
    [SerializeField] private float orbitRadius = 0.35f;
    [SerializeField] private float orbitSpeed = 2.2f;
    [SerializeField] private float orbitFollowSpeed = 4f;
    [SerializeField] private float rotateSpeed = 120f;

    [Header("Ground Clamp")]
    [SerializeField] private LayerMask groundLayerMask;
    [SerializeField] private float groundClearance = 1.6f;
    [SerializeField] private float groundCheckStartHeight = 5f;
    [SerializeField] private float groundCheckDistance = 12f;
    [SerializeField] private float fallbackMinYOffset = -0.5f;

    [Header("Patterns")]
    [SerializeField] private float minPatternDelay = 1.2f;
    [SerializeField] private float maxPatternDelay = 2.8f;
    [SerializeField] private float patternRestTime = 1f;
    [SerializeField] private bool preventSamePatternRepeat = true;
    [SerializeField] private float bladeDirectionAngleOffset = 0f;

    [Header("Attack Warning")]
    [SerializeField] private float attackWarningTime = 0.35f;
    [SerializeField] private Color attackWarningColor = new Color(1f, 0.15f, 0.08f, 0.35f);

    [Header("Stab")]
    [SerializeField] private int stabDamage = 1;
    [SerializeField] private float stabBladeAngleOffset = -90f;
    [SerializeField] private float stabDistance = 8f;
    [SerializeField] private float stabOutTime = 0.18f;
    [SerializeField] private float stabReturnTime = 0.25f;
    [SerializeField] private Vector2 stabHitSize = new Vector2(3.2f, 0.8f);
    [SerializeField] private float stabKnockbackForce = 12f;
    [SerializeField] private float stabKnockbackDuration = 0.2f;

    [Header("Rain")]
    [SerializeField] private int rainDamage = 1;
    [SerializeField] private float rainHeight = 5f;
    [SerializeField] private float rainRiseTime = 0.25f;
    [SerializeField] private float rainWarningTime = 0.35f;
    [SerializeField] private float rainDropTime = 0.22f;
    [SerializeField] private Vector2 rainHitSize = new Vector2(2.6f, 0.95f);
    [SerializeField] private Color warningColor = new Color(0.4f, 0.7f, 1f, 0.35f);
    [SerializeField] private float rainKnockbackForce = 12f;
    [SerializeField] private float rainKnockbackDuration = 0.22f;

    [Header("Slash")]
    [SerializeField] private int slashDamage = 1;
    [SerializeField] private float slashFrontOffset = 1.8f;
    [SerializeField] private float slashWindupTime = 0.35f;
    [SerializeField] private float slashMoveTime = 0.16f;
    [SerializeField] private float slashReturnTime = 0.25f;
    [SerializeField] private float slashLength = 4f;
    [SerializeField] private Vector2 slashHitSize = new Vector2(4.8f, 0.9f);
    [SerializeField] private float slashSwingAngle = 180f;
    [SerializeField] private Color slashWarningColor = new Color(1f, 0.8f, 0.25f, 0.35f);
    [SerializeField] private float slashKnockbackForce = 12f;
    [SerializeField] private float slashKnockbackDuration = 0.2f;

    [Header("Contact")]
    [SerializeField] private bool useTriggerCollider = true;
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float contactDelay = 0.5f;
    [SerializeField] private float contactKnockbackForce = 10f;
    [SerializeField] private float contactKnockbackDuration = 0.2f;

    [Header("Sword Physics")]
    [SerializeField] private bool ignorePlayerPhysicsWithSword = true;
    [SerializeField] private float swordPlayerTouchDistance = 0.05f;

    [Header("Weapon Collision")]
    [SerializeField] private bool ignoreWeaponPhysics = true;
    [SerializeField] private float weaponCollisionRefreshInterval = 0.25f;

    [Header("Hit Effect")]
    [SerializeField] private float hitPunchScale = 0.15f;
    [SerializeField] private float colliderDisableTimeOnHit = 1f;

    [Header("Damage Hitbox")]
    [SerializeField] private bool autoFitDamageHitbox = true;
    [SerializeField] private Vector2 damageHitboxPadding = new Vector2(0.15f, 0.15f);

    private int _currentHealth;
    private int _lastPatternIndex = -1;
    private float _lastContactTime;
    private bool _isDead;
    private bool _isInvincible;
    private bool _isBattleStarted;
    private bool _isUsingPattern;
    private bool _isRestingAfterPattern;
    private bool _hasHitPlayerThisPattern;
    private Transform _player;
    private SpriteRenderer _spriteRenderer;
    private Collider2D[] _colliders;
    private BoxCollider2D _damageHitbox;
    private Color _defaultColor;
    private Vector3 _spawnPosition;
    private Vector3 _homePosition;
    private Quaternion _defaultRotation;
    private Sprite _warningBoxSprite;
    private Sequence _hitSequence;
    private Coroutine _patternCoroutine;
    private Coroutine _colliderDisableCoroutine;
    private Coroutine _invincibleCoroutine;
    private float _nextWeaponCollisionRefreshTime;

    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        SetupDamageHitbox();
        NormalizeAttackHitboxes();
        _colliders = GetComponentsInChildren<Collider2D>();
        SetOwnCollidersTrigger(useTriggerCollider);
        _spawnPosition = transform.position;
        _homePosition = _spawnPosition + orbitOffset;
        _defaultRotation = transform.rotation;

        if (_spriteRenderer != null)
            _defaultColor = _spriteRenderer.color;
    }

    private void OnEnable()
    {
        _currentHealth = maxHealth;
        _lastContactTime = -contactDelay;
        _lastPatternIndex = -1;
        _isDead = false;
        _isInvincible = false;
        _isBattleStarted = false;
        _isUsingPattern = false;
        _isRestingAfterPattern = false;
        _hasHitPlayerThisPattern = false;

        SetOwnCollidersTrigger(useTriggerCollider);
        SetWeaponCollisionIgnored(true, true);
        FindPlayer();
        _homePosition = _spawnPosition + orbitOffset;
        PublishHealth(true, false);
    }

    private void OnDisable()
    {
        SetPlayerCollisionIgnored(false, true);
        SetWeaponCollisionIgnored(false, true);
    }

    private void Update()
    {
        if (_isDead)
            return;

        if (_player == null)
            FindPlayer();

        SetWeaponCollisionIgnored(true, false);
        SetPlayerCollisionIgnored(true);
        TrySwordContactDamagePlayer();

        if (!_isBattleStarted)
        {
            DetectPlayer();
            Orbit();
            return;
        }

        if (!_isUsingPattern && !_isRestingAfterPattern)
            Orbit();
    }

    public void TakeDamage(int damage, Vector2 hitPoint)
    {
        if (damage <= 0 || _isDead || _isInvincible)
            return;

        if (!_isBattleStarted)
            StartBattle();

        StartInvincible();
        DisableCollidersBriefly();
        _currentHealth = Mathf.Max(_currentHealth - damage, 0);
        PublishHealth(false, true);
        PlayHitEffect();

        if (_currentHealth <= 0)
        {
            Die();
            return;
        }

    }

    private void StartInvincible()
    {
        _isInvincible = true;

        if (_invincibleCoroutine != null)
            StopCoroutine(_invincibleCoroutine);

        _invincibleCoroutine = StartCoroutine(InvincibleRoutine());
    }

    private IEnumerator InvincibleRoutine()
    {
        yield return new WaitForSeconds(invincibleTime);
        _isInvincible = false;
        _invincibleCoroutine = null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryContactDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryContactDamage(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryContactDamage(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryContactDamage(collision.collider);
    }

    private void TryContactDamage(Collider2D other)
    {
        if (_isDead || Time.time - _lastContactTime < contactDelay || IsWeapon(other))
            return;

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        PlayerMovement playerMovement = other.GetComponentInParent<PlayerMovement>();

        if (playerHealth == null && playerMovement == null)
            return;

        _lastContactTime = Time.time;

        if (playerHealth != null)
            playerHealth.TakeDamage(contactDamage, transform.position);

        if (playerMovement != null)
            playerMovement.ApplyKnockback(transform.position, contactKnockbackForce, contactKnockbackDuration);
    }

    private void DetectPlayer()
    {
        if (playerLayerMask.value != 0)
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRadius, playerLayerMask);
            if (hit != null && hit.GetComponentInParent<PlayerHealth>() != null)
                StartBattle();

            return;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<PlayerHealth>() != null)
            {
                StartBattle();
                return;
            }
        }
    }

    private void StartBattle()
    {
        if (_isBattleStarted)
            return;

        _isBattleStarted = true;
        PublishHealth(true, true);

        if (_patternCoroutine != null)
            StopCoroutine(_patternCoroutine);

        _patternCoroutine = StartCoroutine(PatternRoutine());
    }

    private IEnumerator PatternRoutine()
    {
        while (!_isDead)
        {
            yield return new WaitForSeconds(Random.Range(minPatternDelay, maxPatternDelay));

            int patternIndex = GetRandomPatternIndex();
            _lastPatternIndex = patternIndex;

            if (patternIndex == 0)
                yield return StabRoutine();
            else if (patternIndex == 1)
                yield return RainRoutine();
            else
                yield return SlashRoutine();

            if (patternRestTime > 0f)
            {
                _isRestingAfterPattern = true;
                yield return new WaitForSeconds(patternRestTime);
                _isRestingAfterPattern = false;
            }
        }
    }

    private int GetRandomPatternIndex()
    {
        if (!preventSamePatternRepeat)
            return Random.Range(0, 3);

        int patternIndex;
        do
        {
            patternIndex = Random.Range(0, 3);
        }
        while (patternIndex == _lastPatternIndex);

        return patternIndex;
    }

    private IEnumerator StabRoutine()
    {
        _isUsingPattern = true;
        _hasHitPlayerThisPattern = false;

        Vector3 startPosition = GetOrbitPosition();
        Vector2 direction = GetDirectionToPlayer();
        Vector3 targetPosition = startPosition + (Vector3)(direction * stabDistance);
        Vector2 stabDirection = ((Vector2)targetPosition - (Vector2)startPosition).normalized;

        transform.DOKill();
        AimStabBladeAtDirection(stabDirection);
        SetPlayerCollisionIgnored(true);

        yield return MoveSword(transform.position, startPosition, stabReturnTime * 0.6f, 0, 0f, 0f, stabHitSize);
        AimStabBladeAtDirection(stabDirection);
        yield return ShowWarningAlongPath(startPosition, targetPosition, stabHitSize, GetDirectionAngle(stabDirection), attackWarningColor, attackWarningTime);
        AimStabBladeAtDirection(stabDirection);
        yield return MoveSword(startPosition, targetPosition, stabOutTime, stabDamage, stabKnockbackForce, stabKnockbackDuration, stabHitSize, true);
        yield return MoveSword(targetPosition, GetOrbitPosition(), stabReturnTime, 0, 0f, 0f, stabHitSize);

        SetPlayerCollisionIgnored(false);
        _isUsingPattern = false;
    }

    private IEnumerator RainRoutine()
    {
        _isUsingPattern = true;
        _hasHitPlayerThisPattern = false;

        Vector3 startPosition = GetOrbitPosition();
        Vector3 dropTarget = _player != null
            ? new Vector3(_player.position.x, _player.position.y, startPosition.z)
            : _homePosition;
        Vector3 highPosition = new Vector3(dropTarget.x, dropTarget.y + rainHeight, startPosition.z);

        transform.DOKill();
        AimBladeAtDirection(Vector2.down);
        SetPlayerCollisionIgnored(true);

        yield return MoveSword(transform.position, startPosition, stabReturnTime * 0.6f, 0, 0f, 0f, rainHitSize);
        yield return MoveSword(startPosition, highPosition, rainRiseTime, 0, 0f, 0f, rainHitSize);
        yield return ShowWarningBox(dropTarget, rainHitSize, 90f, warningColor, Mathf.Max(rainWarningTime, attackWarningTime));
        yield return MoveSword(highPosition, dropTarget, rainDropTime, rainDamage, rainKnockbackForce, rainKnockbackDuration, rainHitSize);

        DamagePlayersInBox(dropTarget, rainHitSize, 90f, rainDamage, rainKnockbackForce, rainKnockbackDuration);

        yield return MoveSword(dropTarget, GetOrbitPosition(), stabReturnTime, 0, 0f, 0f, rainHitSize);

        SetPlayerCollisionIgnored(false);
        _isUsingPattern = false;
    }

    private IEnumerator SlashRoutine()
    {
        _isUsingPattern = true;
        _hasHitPlayerThisPattern = false;
        FindPlayer();

        Vector2 sideDirection = GetHorizontalDirectionToPlayer();
        Vector3 center = _player != null
            ? _player.position + (Vector3)(sideDirection * slashFrontOffset)
            : _homePosition;
        Vector3 startPosition = center - (Vector3)(sideDirection * slashLength * 0.5f);
        Vector3 returnPosition = GetOrbitPosition();
        float swingDirection = sideDirection.x >= 0f ? -1f : 1f;

        transform.DOKill();
        AimBladeAtDirection(sideDirection);
        SetPlayerCollisionIgnored(true);

        yield return MoveSword(transform.position, startPosition, slashReturnTime, 0, 0f, 0f, slashHitSize);
        yield return ShowWarningBox(center, slashHitSize, transform.eulerAngles.z, slashWarningColor, Mathf.Max(slashWindupTime, attackWarningTime));

        yield return SwingSwordAroundHandle(startPosition, swingDirection, slashMoveTime, slashDamage, slashKnockbackForce, slashKnockbackDuration, slashHitSize);
        DamagePlayersInBox(center, slashHitSize, transform.eulerAngles.z, slashDamage, slashKnockbackForce, slashKnockbackDuration);

        yield return MoveSword(transform.position, returnPosition, slashReturnTime, 0, 0f, 0f, slashHitSize);

        SetPlayerCollisionIgnored(false);
        _isUsingPattern = false;
    }

    private IEnumerator MoveSword(Vector3 startPosition, Vector3 targetPosition, float duration, int damage, float knockbackForce, float knockbackDuration, Vector2 hitSize, bool alignToPath = false)
    {
        float elapsed = 0f;
        Vector2 pathDirection = ((Vector2)targetPosition - (Vector2)startPosition).normalized;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            transform.position = ClampAboveGround(Vector3.Lerp(startPosition, targetPosition, t));

            float damageAngle = transform.eulerAngles.z;
            if (alignToPath && pathDirection.sqrMagnitude > 0.001f)
            {
                AimStabBladeAtDirection(pathDirection);
                damageAngle = GetDirectionAngle(pathDirection);
            }

            if (damage > 0 && !_hasHitPlayerThisPattern && DamagePlayersInBox(transform.position, hitSize, damageAngle, damage, knockbackForce, knockbackDuration))
                _hasHitPlayerThisPattern = true;

            yield return null;
        }

        transform.position = ClampAboveGround(targetPosition);

        if (alignToPath && pathDirection.sqrMagnitude > 0.001f)
            AimStabBladeAtDirection(pathDirection);
    }

    private IEnumerator SwingSwordAroundHandle(Vector3 position, float direction, float duration, int damage, float knockbackForce, float knockbackDuration, Vector2 hitSize)
    {
        float elapsed = 0f;
        Quaternion startRotation = transform.rotation * Quaternion.Euler(0f, 0f, -slashSwingAngle * 0.5f * direction);
        Quaternion endRotation = transform.rotation * Quaternion.Euler(0f, 0f, slashSwingAngle * 0.5f * direction);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            transform.position = ClampAboveGround(position);
            transform.rotation = Quaternion.Lerp(startRotation, endRotation, t);

            if (damage > 0 && !_hasHitPlayerThisPattern && DamagePlayersInBox(transform.position, hitSize, transform.eulerAngles.z, damage, knockbackForce, knockbackDuration))
                _hasHitPlayerThisPattern = true;

            yield return null;
        }

        transform.position = ClampAboveGround(position);
        transform.rotation = endRotation;
    }

    private bool DamagePlayersInBox(Vector2 center, Vector2 size, float angle, int damage, float knockbackForce, float knockbackDuration)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, angle);

        foreach (Collider2D hit in hits)
        {
            if (hit == null || IsWeapon(hit))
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

    private void Orbit()
    {
        _homePosition = Vector3.MoveTowards(_homePosition, GetTargetHomePosition(), orbitFollowSpeed * Time.deltaTime);
        transform.position = ClampAboveGround(GetOrbitPosition());
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime, Space.Self);
    }

    private Vector3 GetTargetHomePosition()
    {
        if (_isBattleStarted && _player != null)
            return _player.position + orbitOffset;

        return _spawnPosition + orbitOffset;
    }

    private Vector3 GetOrbitPosition()
    {
        float time = Time.time * orbitSpeed;
        return ClampAboveGround(_homePosition + new Vector3(Mathf.Cos(time), Mathf.Sin(time), 0f) * orbitRadius);
    }

    private Vector3 ClampAboveGround(Vector3 position)
    {
        Vector2 origin = new Vector2(position.x, position.y + groundCheckStartHeight);
        int layerMask = groundLayerMask.value == 0 ? Physics2D.DefaultRaycastLayers : groundLayerMask.value;
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, Vector2.down, groundCheckDistance, layerMask);
        float highestGroundY = float.NegativeInfinity;

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null || hit.collider.isTrigger || IsOwnCollider(hit.collider))
                continue;

            if (hit.collider.GetComponentInParent<PlayerHealth>() != null || IsWeapon(hit.collider))
                continue;

            if (hit.point.y > highestGroundY)
                highestGroundY = hit.point.y;
        }

        if (highestGroundY > float.NegativeInfinity)
            position.y = Mathf.Max(position.y, highestGroundY + groundClearance);
        else
            position.y = Mathf.Max(position.y, _spawnPosition.y + fallbackMinYOffset);

        return position;
    }

    private Vector2 GetDirectionToPlayer()
    {
        if (_player == null)
            return Vector2.right;

        return ((Vector2)_player.position - (Vector2)transform.position).normalized;
    }

    private Vector2 GetHorizontalDirectionToPlayer()
    {
        if (_player == null)
            return Vector2.right;

        return _player.position.x >= transform.position.x ? Vector2.right : Vector2.left;
    }

    private void AimAtDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude <= 0.001f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void AimBladeAtDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude <= 0.001f)
            return;

        transform.rotation = Quaternion.Euler(0f, 0f, GetDirectionAngle(direction) + bladeDirectionAngleOffset);
    }

    private void AimStabBladeAtDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude <= 0.001f)
            return;

        transform.rotation = Quaternion.Euler(0f, 0f, GetDirectionAngle(direction) + bladeDirectionAngleOffset + stabBladeAngleOffset);
    }

    private float GetDirectionAngle(Vector2 direction)
    {
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
            _player = playerObject.transform;
    }

    private bool IsWeapon(Collider2D target)
    {
        if (target == null)
            return false;

        return target.GetComponentInParent<Mace>() != null
               || target.GetComponentInParent<Weapon>() != null
               || target.CompareTag("Weapon");
    }

    private bool IsOwnCollider(Collider2D target)
    {
        if (target == null || _colliders == null)
            return false;

        foreach (Collider2D ownCollider in _colliders)
        {
            if (ownCollider == target)
                return true;
        }

        return false;
    }

    private void TrySwordContactDamagePlayer()
    {
        if (!ignorePlayerPhysicsWithSword || _player == null || Time.time - _lastContactTime < contactDelay)
            return;

        Collider2D[] playerColliders = _player.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D swordCollider in _colliders)
        {
            if (swordCollider == null || !swordCollider.enabled)
                continue;

            foreach (Collider2D playerCollider in playerColliders)
            {
                if (playerCollider == null || !playerCollider.enabled)
                    continue;

                if (IsWeapon(playerCollider))
                    continue;

                ColliderDistance2D distance = swordCollider.Distance(playerCollider);
                if (!distance.isOverlapped && distance.distance > swordPlayerTouchDistance)
                    continue;

                TryContactDamage(playerCollider);
                return;
            }
        }
    }

    private void SetPlayerCollisionIgnored(bool isIgnored, bool force = false)
    {
        if (!force && !isIgnored && ignorePlayerPhysicsWithSword)
            return;

        if (_player == null || _colliders == null)
            return;

        Collider2D[] playerColliders = _player.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D swordCollider in _colliders)
        {
            if (swordCollider == null)
                continue;

            foreach (Collider2D playerCollider in playerColliders)
            {
                if (playerCollider != null && !IsWeapon(playerCollider))
                    Physics2D.IgnoreCollision(swordCollider, playerCollider, isIgnored);
            }
        }
    }

    private void SetWeaponCollisionIgnored(bool isIgnored, bool force)
    {
        if (!ignoreWeaponPhysics || _colliders == null)
            return;

        if (!force && Time.time < _nextWeaponCollisionRefreshTime)
            return;

        _nextWeaponCollisionRefreshTime = Time.time + weaponCollisionRefreshInterval;
        IgnoreCollisionWithMaces(isIgnored);
        IgnoreCollisionWithWeapons(isIgnored);
    }

    private void IgnoreCollisionWithMaces(bool isIgnored)
    {
        Mace[] maces = FindObjectsOfType<Mace>();

        foreach (Mace mace in maces)
        {
            if (mace == null)
                continue;

            IgnoreCollisionWithTargetColliders(mace.GetComponentsInChildren<Collider2D>(), isIgnored);
        }
    }

    private void IgnoreCollisionWithWeapons(bool isIgnored)
    {
        Weapon[] weapons = FindObjectsOfType<Weapon>();

        foreach (Weapon weapon in weapons)
        {
            if (weapon == null)
                continue;

            IgnoreCollisionWithTargetColliders(weapon.GetComponentsInChildren<Collider2D>(), isIgnored);
        }
    }

    private void IgnoreCollisionWithTargetColliders(Collider2D[] targetColliders, bool isIgnored)
    {
        if (targetColliders == null)
            return;

        foreach (Collider2D swordCollider in _colliders)
        {
            if (swordCollider == null)
                continue;

            foreach (Collider2D targetCollider in targetColliders)
            {
                if (targetCollider == null || targetCollider == swordCollider)
                    continue;

                Physics2D.IgnoreCollision(swordCollider, targetCollider, isIgnored);
            }
        }
    }

    private void SetupDamageHitbox()
    {
        if (!autoFitDamageHitbox || _spriteRenderer == null || _spriteRenderer.sprite == null)
            return;

        Transform existing = _spriteRenderer.transform.Find("SwordDamageHitbox");
        GameObject hitboxObject;

        if (existing != null)
        {
            hitboxObject = existing.gameObject;
        }
        else
        {
            hitboxObject = new GameObject("SwordDamageHitbox");
            hitboxObject.transform.SetParent(_spriteRenderer.transform, false);
            hitboxObject.layer = _spriteRenderer.gameObject.layer;
        }

        _damageHitbox = hitboxObject.GetComponent<BoxCollider2D>();
        if (_damageHitbox == null)
            _damageHitbox = hitboxObject.AddComponent<BoxCollider2D>();

        Bounds spriteBounds = _spriteRenderer.sprite.bounds;
        _damageHitbox.offset = spriteBounds.center;
        _damageHitbox.size = new Vector2(
            Mathf.Max(0.05f, spriteBounds.size.x + damageHitboxPadding.x),
            Mathf.Max(0.05f, spriteBounds.size.y + damageHitboxPadding.y));
        _damageHitbox.isTrigger = useTriggerCollider;
    }

    private void NormalizeAttackHitboxes()
    {
        stabHitSize = new Vector2(Mathf.Max(stabHitSize.x, 3.2f), Mathf.Min(stabHitSize.y, 0.85f));
        rainHitSize = new Vector2(Mathf.Max(rainHitSize.x, 2.6f), Mathf.Min(rainHitSize.y, 1.0f));
        slashHitSize = new Vector2(Mathf.Max(slashHitSize.x, 4.8f), Mathf.Min(slashHitSize.y, 0.95f));
    }
    private void SetOwnCollidersTrigger(bool isTrigger)
    {
        if (_colliders == null)
            return;

        foreach (Collider2D swordCollider in _colliders)
        {
            if (swordCollider != null)
                swordCollider.isTrigger = isTrigger;
        }
    }

    private void DisableCollidersBriefly()
    {
        if (colliderDisableTimeOnHit <= 0f || _colliders == null)
            return;

        if (_colliderDisableCoroutine != null)
            StopCoroutine(_colliderDisableCoroutine);

        _colliderDisableCoroutine = StartCoroutine(ColliderDisableRoutine());
    }

    private IEnumerator ColliderDisableRoutine()
    {
        SetOwnCollidersEnabled(false);
        yield return new WaitForSeconds(colliderDisableTimeOnHit);
        SetOwnCollidersEnabled(true);
        SetOwnCollidersTrigger(useTriggerCollider);
        _colliderDisableCoroutine = null;
    }

    private void SetOwnCollidersEnabled(bool isEnabled)
    {
        if (_colliders == null)
            return;

        foreach (Collider2D swordCollider in _colliders)
        {
            if (swordCollider != null)
                swordCollider.enabled = isEnabled;
        }
    }

    private void PublishHealth(bool instant, bool isVisible)
    {
        EventBus.Publish(new OnSwordBossHealthChangeEvent(_currentHealth, maxHealth, instant, isVisible));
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

    private void Die()
    {
        _isDead = true;
        SetPlayerCollisionIgnored(false, true);

        if (_colliderDisableCoroutine != null)
        {
            StopCoroutine(_colliderDisableCoroutine);
            _colliderDisableCoroutine = null;
        }

        if (_invincibleCoroutine != null)
        {
            StopCoroutine(_invincibleCoroutine);
            _invincibleCoroutine = null;
        }

        if (_patternCoroutine != null)
        {
            StopCoroutine(_patternCoroutine);
            _patternCoroutine = null;
        }

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(deathDelay);
        PublishHealth(true, false);
        gameObject.SetActive(false);
    }

    private IEnumerator ShowWarningAlongPath(Vector2 start, Vector2 end, Vector2 hitSize, float angle, Color color, float duration)
    {
        Vector2 direction = end - start;
        Vector2 center = (start + end) * 0.5f;
        Vector2 size = new Vector2(Mathf.Max(hitSize.x, direction.magnitude + hitSize.x), hitSize.y);
        float warningAngle = direction.sqrMagnitude > 0.001f
            ? Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg
            : angle;

        yield return ShowWarningBox(center, size, warningAngle, color, duration);
    }

    private IEnumerator ShowWarningBox(Vector2 center, Vector2 size, float angle, Color color, float duration)
    {
        GameObject warning = CreateWarningBox(center, size, angle, color, duration);
        yield return new WaitForSeconds(duration);

        if (warning != null)
            Destroy(warning);
    }

    private GameObject CreateWarningBox(Vector2 center, Vector2 size, float angle, Color color, float duration)
    {
        GameObject warning = new GameObject("SwordBossWarning");
        warning.transform.position = center;
        warning.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        warning.transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer warningRenderer = warning.AddComponent<SpriteRenderer>();
        warningRenderer.sprite = GetWarningBoxSprite();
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

    private Sprite GetWarningBoxSprite()
    {
        if (_warningBoxSprite != null)
            return _warningBoxSprite;

        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        _warningBoxSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return _warningBoxSprite;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.cyan;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, stabHitSize);
        Gizmos.matrix = Matrix4x4.identity;

        Gizmos.color = Color.blue;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, Quaternion.Euler(0f, 0f, 90f), Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, rainHitSize);
        Gizmos.matrix = Matrix4x4.identity;
    }
}






