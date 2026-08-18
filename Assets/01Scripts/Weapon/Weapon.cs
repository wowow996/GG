using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{
    public static float ActiveDamageMultiplier { get; private set; } = 1f;
    public static float ActiveHitDelayMultiplier { get; private set; } = 1f;

    [Header("Rotation")]
    [SerializeField] private float maxRotateSpeed = 720f;
    [SerializeField] private float rotateAcceleration = 900f;
    [SerializeField] private float rotateDeceleration = 1200f;
    [SerializeField] private float mouseSwingAssist = 520f;
    [SerializeField] private float mouseSwingDecay = 1800f;
    [SerializeField] private float mouseSwingDeadZone = 0.02f;
    [SerializeField] private float angleDeadZone = 1f;

    [Header("Spin Attack")]
    [SerializeField] private KeyCode spinKey = KeyCode.Q;
    [SerializeField] private int spinTurns = 5;
    [SerializeField] private float spinDuration = 0.5f;
    [SerializeField] private float spinCooldown = 2f;
    [SerializeField] private bool reverseSpin = true;
    [SerializeField] private bool requireSpinPurchase = true;
    [SerializeField] private string spinItemID = "MaceSpin";
    [SerializeField] private Image spinCooldownOverlay;
    [SerializeField] private float spinDamageMultiplier = 2f;
    [SerializeField] private float spinHitDelayMultiplier = 0.45f;

    private float _currentRotateSpeed;
    private float _swingAssistVelocity;
    private float _lastSpinTime = -999f;
    private bool _isSpinning;
    private Coroutine _spinCoroutine;

    private void Start()
    {
        if (spinCooldownOverlay != null)
            spinCooldownOverlay.fillAmount = 0f;

        RefreshSpinIcon();
    }

    private void OnDisable()
    {
        if (_isSpinning)
            ResetSpinDamageBonus();
    }

    private void Update()
    {
        if (Input.GetKeyDown(spinKey) && !_isSpinning && CanUseSpin() && CanSpinByCooldown())
            _spinCoroutine = StartCoroutine(SpinRoutine());

        UpdateCooldownUI();

        if (_isSpinning)
            return;

        if (Camera.main == null)
            return;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = transform.position.z;

        Vector2 dir = mousePos - transform.position;
        if (dir.sqrMagnitude < 0.001f)
            return;

        AddMouseSwingAssist(dir);

        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 180f;
        float currentAngle = transform.eulerAngles.z;
        float angleDelta = Mathf.DeltaAngle(currentAngle, targetAngle);

        float targetSpeed = Mathf.Abs(angleDelta) > angleDeadZone ? maxRotateSpeed : 0f;
        float speedChange = targetSpeed > _currentRotateSpeed ? rotateAcceleration : rotateDeceleration;
        _currentRotateSpeed = Mathf.MoveTowards(_currentRotateSpeed, targetSpeed, speedChange * Time.deltaTime);

        float followStep = Mathf.Sign(angleDelta) * _currentRotateSpeed * Time.deltaTime;
        if (Mathf.Abs(followStep) > Mathf.Abs(angleDelta))
            followStep = angleDelta;

        float assistStep = _swingAssistVelocity * Time.deltaTime;
        _swingAssistVelocity = Mathf.MoveTowards(_swingAssistVelocity, 0f, mouseSwingDecay * Time.deltaTime);

        transform.rotation = Quaternion.Euler(0f, 0f, currentAngle + followStep + assistStep);
    }

    private void AddMouseSwingAssist(Vector2 dirToMouse)
    {
        Vector2 mouseDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
        if (mouseDelta.sqrMagnitude < mouseSwingDeadZone * mouseSwingDeadZone)
            return;

        Vector2 radial = dirToMouse.normalized;
        float circularInput = radial.x * mouseDelta.y - radial.y * mouseDelta.x;
        if (Mathf.Abs(circularInput) < mouseSwingDeadZone)
            return;

        _swingAssistVelocity += circularInput * mouseSwingAssist;
        _swingAssistVelocity = Mathf.Clamp(_swingAssistVelocity, -maxRotateSpeed, maxRotateSpeed);
    }

    private bool CanUseSpin()
    {
        return !requireSpinPurchase || ShopInventory.Has(spinItemID);
    }

    private bool CanSpinByCooldown()
    {
        return Time.time - _lastSpinTime >= spinCooldown;
    }

    private void UpdateCooldownUI()
    {
        RefreshSpinIcon();

        if (spinCooldownOverlay == null)
            return;

        float cooldownLeft = spinCooldown - (Time.time - _lastSpinTime);
        spinCooldownOverlay.fillAmount = Mathf.Clamp01(cooldownLeft / spinCooldown);
    }

    private void RefreshSpinIcon()
    {
        if (spinCooldownOverlay == null)
            return;

        Transform iconRoot = spinCooldownOverlay.transform.parent;
        if (iconRoot != null)
            iconRoot.gameObject.SetActive(CanUseSpin());
    }

    private IEnumerator SpinRoutine()
    {
        _isSpinning = true;
        _lastSpinTime = Time.time;
        _currentRotateSpeed = 0f;
        _swingAssistVelocity = 0f;
        ActiveDamageMultiplier = Mathf.Max(1f, spinDamageMultiplier);
        ActiveHitDelayMultiplier = Mathf.Clamp(spinHitDelayMultiplier, 0.1f, 1f);

        float elapsed = 0f;
        float startAngle = transform.eulerAngles.z;
        float spinDirection = reverseSpin ? -1f : 1f;
        float targetAngle = startAngle + 360f * spinTurns * spinDirection;

        while (elapsed < spinDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / spinDuration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            float angle = Mathf.Lerp(startAngle, targetAngle, smoothT);
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }

        transform.rotation = Quaternion.Euler(0f, 0f, targetAngle);
        ResetSpinDamageBonus();
        _isSpinning = false;
        _spinCoroutine = null;
    }

    private static void ResetSpinDamageBonus()
    {
        ActiveDamageMultiplier = 1f;
        ActiveHitDelayMultiplier = 1f;
    }
}

