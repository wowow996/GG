using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Slider healthBar;
    [SerializeField] private Slider backgroundBar;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private float healthBarSpeed = 0.1f;
    [SerializeField] private float backgroundBarSpeed = 0.5f;

    [Header("Boss Health")]
    [SerializeField] private Slider bossHealthBar;
    [SerializeField] private Slider bossBackgroundBar;
    [SerializeField] private GameObject bossHealthUI;
    [SerializeField] private float bossHealthBarSpeed = 0.1f;
    [SerializeField] private float bossBackgroundBarSpeed = 0.5f;

    [Header("Sword Boss Health")]
    [SerializeField] private Slider swordBossHealthBar;
    [SerializeField] private Slider swordBossBackgroundBar;
    [SerializeField] private GameObject swordBossHealthUI;
    [SerializeField] private float swordBossHealthBarSpeed = 0.1f;
    [SerializeField] private float swordBossBackgroundBarSpeed = 0.5f;

    private void Awake()
    {
        if (health == null)
            health = FindObjectOfType<PlayerHealth>();
    }

    private void OnEnable()
    {
        EventBus.Subscribe<OnHealthChangeEvent>(OnHealthChangeHandler);
        EventBus.Subscribe<OnBossHealthChangeEvent>(OnBossHealthChangeHandler);
        EventBus.Subscribe<OnSwordBossHealthChangeEvent>(OnSwordBossHealthChangeHandler);
    }

    private void Start()
    {
        RefreshHealthUI(true);

        if (bossHealthUI != null)
            bossHealthUI.SetActive(false);

        if (swordBossHealthUI != null)
            swordBossHealthUI.SetActive(false);
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<OnHealthChangeEvent>(OnHealthChangeHandler);
        EventBus.UnSubscribe<OnBossHealthChangeEvent>(OnBossHealthChangeHandler);
        EventBus.UnSubscribe<OnSwordBossHealthChangeEvent>(OnSwordBossHealthChangeHandler);
    }

    private void OnHealthChangeHandler(OnHealthChangeEvent e)
    {
        RefreshHealthUI(false);
    }

    private void OnBossHealthChangeHandler(OnBossHealthChangeEvent e)
    {
        RefreshBossHealthUI(e.currentHealth, e.maxHealth, e.instant, e.isVisible);
    }

    private void OnSwordBossHealthChangeHandler(OnSwordBossHealthChangeEvent e)
    {
        RefreshSwordBossHealthUI(e.currentHealth, e.maxHealth, e.instant, e.isVisible);
    }

    private void RefreshHealthUI(bool instant)
    {
        if (health == null || healthBar == null || backgroundBar == null)
            return;

        healthBar.maxValue = health.maxHealth;
        backgroundBar.maxValue = health.maxHealth;

        if (instant)
        {
            healthBar.value = health._currentHealth;
            backgroundBar.value = health._currentHealth;
            return;
        }

        healthBar.DOValue(health._currentHealth, healthBarSpeed);
        backgroundBar.DOValue(health._currentHealth, backgroundBarSpeed);
    }

    private void RefreshBossHealthUI(int currentHealth, int maxHealth, bool instant, bool isVisible)
    {
        if (bossHealthBar == null || bossBackgroundBar == null)
            return;

        if (bossHealthUI != null)
            bossHealthUI.SetActive(isVisible && currentHealth > 0);

        bossHealthBar.maxValue = maxHealth;
        bossBackgroundBar.maxValue = maxHealth;

        if (instant)
        {
            bossHealthBar.value = currentHealth;
            bossBackgroundBar.value = currentHealth;
            return;
        }

        bossHealthBar.DOValue(currentHealth, bossHealthBarSpeed);
        bossBackgroundBar.DOValue(currentHealth, bossBackgroundBarSpeed);
    }

    private void RefreshSwordBossHealthUI(int currentHealth, int maxHealth, bool instant, bool isVisible)
    {
        if (swordBossHealthBar == null || swordBossBackgroundBar == null)
            return;

        if (swordBossHealthUI != null)
            swordBossHealthUI.SetActive(isVisible && currentHealth > 0);

        swordBossHealthBar.maxValue = maxHealth;
        swordBossBackgroundBar.maxValue = maxHealth;

        if (instant)
        {
            swordBossHealthBar.value = currentHealth;
            swordBossBackgroundBar.value = currentHealth;
            return;
        }

        swordBossHealthBar.DOValue(currentHealth, swordBossHealthBarSpeed);
        swordBossBackgroundBar.DOValue(currentHealth, swordBossBackgroundBarSpeed);
    }
}

