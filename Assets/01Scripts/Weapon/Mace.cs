using System.Collections.Generic;
using UnityEngine;

public class Mace : MonoBehaviour
{
    [Header("Hit Detection")]
    [SerializeField] private float hitRadius = 0.8f;
    [SerializeField] private float minHitSpeed = 4f;
    [SerializeField] private float sameTargetHitDelay = 0.35f;

    [Header("Damage")]
    [SerializeField] private int minDamage = 1;
    [SerializeField] private int maxDamage = 5;
    [SerializeField] private float speedForMaxDamage = 18f;
    [SerializeField] private float damageBuildSpeed = 8f;
    [SerializeField] private float damageFallSpeed = 12f;
    [SerializeField] private float passThroughTimeAfterHit = 0.3f;

    [Header("World Collision")]
    [SerializeField] private bool ignoreGroundCollision = true;
    [SerializeField] private string groundTag = "Ground";

    [Header("Trail")]
    [SerializeField] private bool useTrail = true;
    [SerializeField] private float trailMinSpeed = 7f;
    [SerializeField] private float trailInterval = 0.035f;
    [SerializeField] private float trailLifeTime = 0.18f;
    [SerializeField] private int trailPoolSize = 8;
    [SerializeField] private Color trailColor = new Color(0.75f, 0.9f, 1f, 0.35f);

    private readonly Dictionary<Component, float> _lastHitTimes = new Dictionary<Component, float>();
    private Collider2D[] _colliders;
    private bool[] _originalTriggerStates;
    private Vector2 _lastPosition;
    private float _currentDamage;
    private float _currentSpeed;
    private Coroutine _passThroughCoroutine;
    private SpriteRenderer _trailSource;
    private SpriteRenderer[] _trailRenderers;
    private float[] _trailTimers;
    private float _nextTrailTime;

    private void Awake()
    {
        _colliders = GetComponentsInChildren<Collider2D>();
        _originalTriggerStates = new bool[_colliders.Length];
        for (int i = 0; i < _colliders.Length; i++)
            _originalTriggerStates[i] = _colliders[i] != null && _colliders[i].isTrigger;

        IgnoreGroundCollisions();
        SetupTrail();
        _lastPosition = transform.position;
        _currentDamage = minDamage;
    }

    private void FixedUpdate()
    {
        UpdateSwingSpeed();
        UpdateTrail();
        UpdateDamagePower();
        HitDummiesInRange();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHit(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryHit(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryHitCollision(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryHitCollision(collision);
    }

    private void UpdateSwingSpeed()
    {
        Vector2 currentPosition = transform.position;
        _currentSpeed = (currentPosition - _lastPosition).magnitude / Time.fixedDeltaTime;
        _lastPosition = currentPosition;
    }
    private void SetupTrail()
    {
        if (!useTrail)
            return;

        _trailSource = GetComponentInChildren<SpriteRenderer>();
        if (_trailSource == null)
            return;

        int poolSize = Mathf.Max(1, trailPoolSize);
        _trailRenderers = new SpriteRenderer[poolSize];
        _trailTimers = new float[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            GameObject trailObject = new GameObject("MaceTrail");
            trailObject.transform.SetParent(null);
            SpriteRenderer trailRenderer = trailObject.AddComponent<SpriteRenderer>();
            trailRenderer.enabled = false;
            trailObject.SetActive(false);
            _trailRenderers[i] = trailRenderer;
        }
    }

    private void UpdateTrail()
    {
        if (!useTrail || _trailSource == null || _trailRenderers == null)
            return;

        FadeTrailImages();

        if (_currentSpeed < trailMinSpeed || Time.time < _nextTrailTime)
            return;

        SpawnTrailImage();
        _nextTrailTime = Time.time + Mathf.Max(0.01f, trailInterval);
    }

    private void SpawnTrailImage()
    {
        int index = GetAvailableTrailIndex();
        SpriteRenderer trailRenderer = _trailRenderers[index];
        if (trailRenderer == null)
            return;

        trailRenderer.sprite = _trailSource.sprite;
        trailRenderer.flipX = _trailSource.flipX;
        trailRenderer.flipY = _trailSource.flipY;
        trailRenderer.sortingLayerID = _trailSource.sortingLayerID;
        trailRenderer.sortingOrder = _trailSource.sortingOrder - 1;
        trailRenderer.transform.position = _trailSource.transform.position;
        trailRenderer.transform.rotation = _trailSource.transform.rotation;
        trailRenderer.transform.localScale = _trailSource.transform.lossyScale;
        trailRenderer.color = trailColor;
        trailRenderer.enabled = true;
        trailRenderer.gameObject.SetActive(true);
        _trailTimers[index] = Mathf.Max(0.01f, trailLifeTime);
    }

    private int GetAvailableTrailIndex()
    {
        int bestIndex = 0;
        float lowestTimer = float.MaxValue;

        for (int i = 0; i < _trailTimers.Length; i++)
        {
            if (_trailTimers[i] <= 0f)
                return i;

            if (_trailTimers[i] < lowestTimer)
            {
                lowestTimer = _trailTimers[i];
                bestIndex = i;
            }
        }

        return bestIndex;
    }

    private void FadeTrailImages()
    {
        for (int i = 0; i < _trailRenderers.Length; i++)
        {
            SpriteRenderer trailRenderer = _trailRenderers[i];
            if (trailRenderer == null || _trailTimers[i] <= 0f)
                continue;

            _trailTimers[i] -= Time.fixedDeltaTime;
            float alphaPercent = Mathf.Clamp01(_trailTimers[i] / Mathf.Max(0.01f, trailLifeTime));
            Color color = trailColor;
            color.a *= alphaPercent;
            trailRenderer.color = color;

            if (_trailTimers[i] <= 0f)
            {
                trailRenderer.enabled = false;
                trailRenderer.gameObject.SetActive(false);
            }
        }
    }

    private void OnDisable()
    {
        if (_trailRenderers == null)
            return;

        for (int i = 0; i < _trailRenderers.Length; i++)
        {
            if (_trailRenderers[i] == null)
                continue;

            _trailRenderers[i].enabled = false;
            _trailRenderers[i].gameObject.SetActive(false);
            _trailTimers[i] = 0f;
        }
    }

    private void UpdateDamagePower()
    {
        float speedPercent = Mathf.InverseLerp(minHitSpeed, speedForMaxDamage, _currentSpeed);
        float targetDamage = Mathf.Lerp(minDamage, maxDamage, speedPercent);
        float changeSpeed = targetDamage > _currentDamage ? damageBuildSpeed : damageFallSpeed;
        _currentDamage = Mathf.MoveTowards(_currentDamage, targetDamage, changeSpeed * Time.fixedDeltaTime);
    }

    private void HitDummiesInRange()
    {
        if (_currentSpeed < minHitSpeed)
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, hitRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<Boss>() != null)
                continue;

            TryHit(hit);
        }
    }

    private void TryHit(Collider2D hit)
    {
        if (_currentSpeed < minHitSpeed)
            return;

        if (hit.GetComponentInParent<PlayerHealth>() != null)
            return;

        if (IsBossGuardObject(hit))
        {
            return;
        }

        IDamageable damageable = FindDamageable(hit);
        Component damageableComponent = damageable as Component;
        if (damageable == null || damageableComponent == null)
            return;

        if (damageableComponent.GetComponentInParent<PlayerHealth>() != null)
            return;

        if (!CanHit(damageableComponent))
            return;

        _lastHitTimes[damageableComponent] = Time.time;
        damageable.TakeDamage(GetFinalDamage(), transform.position);
        GameAudio.PlayMaceHit();
        StartPassThrough();
    }

    private void TryHitCollision(Collision2D collision)
    {
        if (collision.collider != null && !IsOwnCollider(collision.collider))
            TryHit(collision.collider);

        if (collision.otherCollider != null && !IsOwnCollider(collision.otherCollider))
            TryHit(collision.otherCollider);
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

    private int GetFinalDamage()
    {
        return Mathf.Max(1, Mathf.RoundToInt(_currentDamage * Weapon.ActiveDamageMultiplier));
    }

    private bool CanHit(Component target)
    {
        float hitDelay = sameTargetHitDelay * Weapon.ActiveHitDelayMultiplier;
        return !_lastHitTimes.TryGetValue(target, out float lastHitTime)
               || Time.time - lastHitTime >= hitDelay;
    }

    private bool IsBossGuardObject(Collider2D hit)
    {
        if (hit.GetComponentInParent<SwordBoss>() != null)
            return false;

        Transform current = hit.transform;

        while (current != null)
        {
            if ((current.name.Contains("Shield") || current.name.Contains("Sword"))
                && current.GetComponentInParent<Boss>() != null)
            {
                return true;
            }

            current = current.parent;
        }

        return false;
    }

    private void StartPassThrough()
    {
        if (passThroughTimeAfterHit <= 0f || _colliders == null || _colliders.Length == 0)
            return;

        if (_passThroughCoroutine != null)
            StopCoroutine(_passThroughCoroutine);

        _passThroughCoroutine = StartCoroutine(PassThroughRoutine());
    }

    private System.Collections.IEnumerator PassThroughRoutine()
    {
        SetCollidersTrigger(true);
        yield return new WaitForSeconds(passThroughTimeAfterHit);
        SetCollidersTrigger(false);
        _passThroughCoroutine = null;
    }

    private void SetCollidersTrigger(bool isTrigger)
    {
        for (int i = 0; i < _colliders.Length; i++)
        {
            Collider2D maceCollider = _colliders[i];
            if (maceCollider != null)
                maceCollider.isTrigger = isTrigger || _originalTriggerStates[i];
        }
    }

    private void IgnoreGroundCollisions()
    {
        if (!ignoreGroundCollision || _colliders == null)
            return;

        Collider2D[] sceneColliders = FindObjectsOfType<Collider2D>(true);
        foreach (Collider2D sceneCollider in sceneColliders)
        {
            if (!IsGroundCollider(sceneCollider))
                continue;

            foreach (Collider2D maceCollider in _colliders)
            {
                if (maceCollider != null && maceCollider != sceneCollider)
                    Physics2D.IgnoreCollision(maceCollider, sceneCollider, true);
            }
        }
    }

    private bool IsGroundCollider(Collider2D target)
    {
        if (target == null || string.IsNullOrEmpty(groundTag))
            return false;

        Transform current = target.transform;
        while (current != null)
        {
            if (current.CompareTag(groundTag))
                return true;

            current = current.parent;
        }

        return false;
    }

    private IDamageable FindDamageable(Collider2D hit)
    {
        MonoBehaviour[] behaviours = hit.GetComponentsInParent<MonoBehaviour>();
        foreach (MonoBehaviour behaviour in behaviours)
        {
            if (behaviour is IDamageable damageable)
                return damageable;
        }

        return null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}




