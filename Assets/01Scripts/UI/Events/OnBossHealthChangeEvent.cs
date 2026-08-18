public struct OnBossHealthChangeEvent
{
    public int currentHealth;
    public int maxHealth;
    public bool instant;
    public bool isVisible;

    public OnBossHealthChangeEvent(int currentHealth, int maxHealth, bool instant, bool isVisible)
    {
        this.currentHealth = currentHealth;
        this.maxHealth = maxHealth;
        this.instant = instant;
        this.isVisible = isVisible;
    }
}

