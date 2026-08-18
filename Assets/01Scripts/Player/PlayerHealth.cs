using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health")] [SerializeField] public int maxHealth { get; private set; } = 10;
    [SerializeField] private float invincibleTime = 0.5f;
    [SerializeField] private string gameOverSceneName = "GameOver";
    [SerializeField] private float gameOverDelay = 0.2f;
    [SerializeField] private int checkpointDeathLimit = 3;
    [SerializeField] private string forceGameOverFromScene = "02Chapter";

    [Header("Hit Feedback")]
    [SerializeField] private float punchScale = 0.2f;
    [SerializeField] private float shakeStrength = 0.12f;
    [SerializeField] private bool disableCollidersOnDamage = true;
    [SerializeField] private float colliderDisableTimeOnDamage = 1f;
    [SerializeField] private Collider2D[] collidersToDisableOnDamage;

    [Header("Potion")]
    [SerializeField] private KeyCode potionKey = KeyCode.C;
    [SerializeField] private float potionHealPercent = 0.5f;
    [SerializeField] private GameObject potionIcon;
    [SerializeField] private string potionItemID = "Potion";

    public int _currentHealth { get; private set; }
    private SpriteRenderer _spriteRenderer;
    private Collider2D[] _colliders;
    private Color _defaultColor;
    private Vector3 _defaultScale;
    private bool _isInvincible;
    private bool _isDead;
    private Sequence _hitSequence;
    private PlayerMovement _movement;
    private Coroutine _temporaryInvincibleCoroutine;
    private Coroutine _colliderDisableCoroutine;

    private void Awake()
    {
        Time.timeScale = 1f;
        _currentHealth = maxHealth;
        _movement = GetComponent<PlayerMovement>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _colliders = GetComponentsInChildren<Collider2D>();

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        Physics2D.IgnoreLayerCollision(gameObject.layer, 0, false);
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer >= 0)
            Physics2D.IgnoreLayerCollision(gameObject.layer, groundLayer, false);

        foreach (TilemapCollider2D tilemapCollider in FindObjectsOfType<TilemapCollider2D>())
        {
            Physics2D.IgnoreLayerCollision(gameObject.layer, tilemapCollider.gameObject.layer, false);
            tilemapCollider.enabled = true;
            if (tilemapCollider.hasTilemapChanges)
                tilemapCollider.ProcessTilemapChanges();

            CompositeCollider2D composite = tilemapCollider.GetComponent<CompositeCollider2D>();
            if (composite != null && composite.enabled)
                composite.GenerateGeometry();
        }

        Physics2D.SyncTransforms();
        EnsureBuildFloor();

        foreach (Collider2D playerCollider in _colliders)
        {
            if (playerCollider != null && !playerCollider.isTrigger)
                playerCollider.enabled = true;
        }
        _defaultScale = transform.localScale;
        CheckpointData.ApplyToPlayer(transform);
        if (_spriteRenderer != null)
        {
            _defaultColor = _spriteRenderer.color;
            RestoreSprite();
        }
    }

    private void EnsureBuildFloor()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        bool isGameplayScene = sceneName == "01Tutorial"
                               || sceneName == "02Chapter"
                               || sceneName == "03Store"
                               || sceneName == "04GoBoss"
                               || sceneName == "05Boss";

        if (Application.isEditor || !isGameplayScene)
            return;

        if (GameObject.Find("BuildFloorFallbackColliders") != null)
            return;

        foreach (TilemapCollider2D tilemapCollider in FindObjectsOfType<TilemapCollider2D>())
        {
            if (tilemapCollider.isTrigger)
                continue;

            Tilemap tilemap = tilemapCollider.GetComponent<Tilemap>();
            if (tilemap == null)
                continue;

            GameObject fallback = new GameObject("BuildFloorFallbackColliders");
            fallback.layer = tilemapCollider.gameObject.layer;
            fallback.tag = "Ground";
            fallback.transform.SetParent(tilemap.transform, false);

            BoundsInt bounds = tilemap.cellBounds;
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                int runStart = int.MinValue;

                for (int x = bounds.xMin; x <= bounds.xMax; x++)
                {
                                        Vector3Int cell = new Vector3Int(x, y, 0);
                    bool hasTile = x < bounds.xMax
                                   && tilemap.HasTile(cell)
                                   && tilemap.GetColliderType(cell) != Tile.ColliderType.None;

                    if (hasTile && runStart == int.MinValue)
                    {
                        runStart = x;
                        continue;
                    }

                    if (!hasTile && runStart != int.MinValue)
                    {
                        AddTileRunCollider(fallback, tilemap, runStart, x, y);
                        runStart = int.MinValue;
                    }
                }
            }

            tilemapCollider.enabled = false;
            CompositeCollider2D composite = tilemapCollider.GetComponent<CompositeCollider2D>();
            if (composite != null)
                composite.enabled = false;
        }

        Physics2D.SyncTransforms();
    }

    private static void AddTileRunCollider(GameObject target, Tilemap tilemap, int startX, int endX, int y)
    {
        Vector3 minimum = tilemap.CellToLocal(new Vector3Int(startX, y, 0));
        Vector3 maximum = tilemap.CellToLocal(new Vector3Int(endX, y + 1, 0));

        BoxCollider2D box = target.AddComponent<BoxCollider2D>();
        box.offset = (minimum + maximum) * 0.5f;
        box.size = new Vector2(Mathf.Abs(maximum.x - minimum.x), Mathf.Abs(maximum.y - minimum.y));
        box.isTrigger = false;
    }

    private void OnEnable()
    {
        Time.timeScale = 1f;
        _isDead = false;
        SetDamageCollidersEnabled(true);
        SetEnemyCollisionIgnored(false);
        RestoreSprite();
        ShopInventory.ApplyRespawnResetIfNeeded();
        RefreshPotionIcon();
        EventBus.Publish(new OnHealthChangeEvent());
    }

    private void OnDisable()
    {
        SetDamageCollidersEnabled(true);
        SetEnemyCollisionIgnored(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(potionKey))
            UsePotion();
    }

    public void TakeDamage(int damage, Vector2 hitPoint)
    {
        if (damage <= 0 || _isInvincible || _currentHealth <= 0 || _isDead)
            return;

        _currentHealth = Mathf.Max(_currentHealth - damage, 0);
        _isInvincible = true;
        DisableDamageCollidersBriefly();
        EventBus.Publish(new OnHealthChangeEvent());
        _movement?.SetKnockback(true);

        if (_currentHealth <= 0)
        {
                        GameAudio.PlayPlayerDeath();
_isDead = true;
            StartCoroutine(GameOverRoutine());
            return;
        }

        GameAudio.PlayPlayerHit();
        StartCoroutine(HitRoutine());
    }

    public void SetTemporaryInvincible(float duration)
    {
        if (_isDead || duration <= 0f)
            return;

        if (_temporaryInvincibleCoroutine != null)
            StopCoroutine(_temporaryInvincibleCoroutine);

        _temporaryInvincibleCoroutine = StartCoroutine(TemporaryInvincibleRoutine(duration));
    }

    private IEnumerator TemporaryInvincibleRoutine(float duration)
    {
        _isInvincible = true;
        yield return new WaitForSeconds(duration);
        _isInvincible = false;
        _temporaryInvincibleCoroutine = null;
    }

    private void UsePotion()
    {
        if (_isDead || _currentHealth >= maxHealth)
            return;

        if (!ShopInventory.Has(potionItemID))
            return;

        int healAmount = Mathf.CeilToInt(maxHealth * potionHealPercent);
        if (Heal(healAmount))
        {
            ShopInventory.Consume(potionItemID);
            GameAudio.PlayPotion();
            RefreshPotionIcon();
        }
    }

    public bool Heal(int amount)
    {
        if (amount <= 0 || _isDead || _currentHealth <= 0)
            return false;

        int beforeHealth = _currentHealth;
        _currentHealth = Mathf.Min(_currentHealth + amount, maxHealth);

        if (_currentHealth == beforeHealth)
            return false;

        EventBus.Publish(new OnHealthChangeEvent());
        return true;
    }

    private void RefreshPotionIcon()
    {
        if (potionIcon != null)
            potionIcon.SetActive(ShopInventory.Has(potionItemID));
    }

    private IEnumerator HitRoutine()
    {
        PlayHitTween();

        yield return new WaitForSeconds(0.3f);

        _movement?.SetKnockback(false);

        yield return new WaitForSeconds(Mathf.Max(0f, invincibleTime - 0.3f));

        transform.localScale = _defaultScale;
        RestoreSprite();

        _isInvincible = false;
    }

    private IEnumerator GameOverRoutine()
    {
        _hitSequence?.Kill();
        transform.DOKill();
        _spriteRenderer?.DOKill();

        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(gameOverDelay);
        Time.timeScale = 1f;
        string activeSceneName = SceneManager.GetActiveScene().name;
        bool forceGameOver = activeSceneName == forceGameOverFromScene;
        bool canRespawn = !forceGameOver && CheckpointData.CanRespawnAfterDeath(checkpointDeathLimit);
        string sceneToLoad = canRespawn ? activeSceneName : gameOverSceneName;

        if (canRespawn)
        {
            ShopInventory.MarkRespawnResetPending();
            ShopInventory.ResetConsumablesForLife();
        }
        else
        {
            CheckpointData.Clear();
        }

        SceneManager.LoadScene(sceneToLoad);
    }

    private void DisableDamageCollidersBriefly()
    {
        if (!disableCollidersOnDamage || colliderDisableTimeOnDamage <= 0f)
            return;

        if (_colliderDisableCoroutine != null)
            StopCoroutine(_colliderDisableCoroutine);

        _colliderDisableCoroutine = StartCoroutine(DamageColliderDisableRoutine());
    }

    private IEnumerator DamageColliderDisableRoutine()
    {
        SetEnemyCollisionIgnored(true);
        SetDamageCollidersEnabled(false);
        yield return new WaitForSeconds(colliderDisableTimeOnDamage);
        SetDamageCollidersEnabled(true);
        SetEnemyCollisionIgnored(false);
        _colliderDisableCoroutine = null;
    }

    private void SetDamageCollidersEnabled(bool isEnabled)
    {
        if (collidersToDisableOnDamage == null || collidersToDisableOnDamage.Length == 0)
            return;

        foreach (Collider2D targetCollider in collidersToDisableOnDamage)
        {
            if (targetCollider == null || !targetCollider.isTrigger)
                continue;

            targetCollider.enabled = isEnabled;
        }
    }

    private void SetEnemyCollisionIgnored(bool isIgnored)
    {
        SetCollisionIgnoredWithTargets(FindObjectsOfType<Enemy>(), isIgnored);
        SetCollisionIgnoredWithTargets(FindObjectsOfType<Boss>(), isIgnored);
        SetCollisionIgnoredWithTargets(FindObjectsOfType<SwordBoss>(), isIgnored);
    }

    private void SetCollisionIgnoredWithTargets<T>(T[] targets, bool isIgnored) where T : Component
    {
        if (_colliders == null || targets == null)
            return;

        foreach (T target in targets)
        {
            if (target == null)
                continue;

            Collider2D[] targetColliders = target.GetComponentsInChildren<Collider2D>();
            foreach (Collider2D playerCollider in _colliders)
            {
                if (playerCollider == null)
                    continue;

                if (IsWeaponCollider(playerCollider))
                    continue;

                foreach (Collider2D targetCollider in targetColliders)
                {
                    if (targetCollider != null)
                        Physics2D.IgnoreCollision(playerCollider, targetCollider, isIgnored);
                }
            }
        }
    }

    private bool IsWeaponCollider(Collider2D target)
    {
        if (target == null)
            return false;

        return target.GetComponentInParent<Mace>() != null
               || target.GetComponentInParent<Weapon>() != null
               || target.CompareTag("Weapon");
    }

    private void PlayHitTween()
    {
        _hitSequence?.Kill();
        transform.DOKill();
        _spriteRenderer?.DOKill();

        _hitSequence = DOTween.Sequence();

        if (_spriteRenderer != null)
        {
            Transform visual = _spriteRenderer.transform;
            if (visual != transform)
            {
                _hitSequence.Join(visual.DOShakePosition(invincibleTime, shakeStrength, 12, 90f, false, true));
                _hitSequence.Join(visual.DOPunchScale(Vector3.one * punchScale, 0.2f, 6, 0.5f));
            }

            _hitSequence.Join(_spriteRenderer.DOFade(0.25f, invincibleTime * 0.15f)
                .SetLoops(6, LoopType.Yoyo));
        }
    }

    private void RestoreSprite()
    {
        if (_spriteRenderer == null)
            return;

        _spriteRenderer.enabled = true;
        _spriteRenderer.color = _defaultColor.a <= 0f ? Color.white : _defaultColor;
    }
    
}








