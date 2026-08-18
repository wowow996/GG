using System.Collections;
using UnityEngine;

public class GameAudio : MonoBehaviour
{
    private const string MasterVolumeKey = "Audio.MasterVolume";
    private const string BgmVolumeKey = "Audio.BgmVolume";
    private const string SfxVolumeKey = "Audio.SfxVolume";

    public static GameAudio Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
            return;

        GameObject audioObject = new GameObject("GameAudio");
        audioObject.AddComponent<GameAudio>();
    }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Volume")]
    [Range(0f, 1f)] [SerializeField] private float masterVolume = 1f;
    [Range(0f, 1f)] [SerializeField] private float bgmVolume = 0.6f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;
    [Min(0f)] [SerializeField] private float bgmRepeatDelay = 3f;

    [Header("Clips")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip dashClip;
    [SerializeField] private AudioClip maceHitClip;
    [SerializeField] private AudioClip playerHitClip;
    [SerializeField] private AudioClip playerDeathClip;
    [SerializeField] private AudioClip potionClip;
    [SerializeField] private AudioClip checkpointClip;

    private Coroutine _bgmLoopCoroutine;

    public float MasterVolume => masterVolume;
    public float BgmVolume => bgmVolume;
    public float SfxVolume => sfxVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadVolumes();
        LoadFallbackClips();
        PrepareSources();
        ApplyVolumes();
        PlayBgm();
    }

    private void LoadFallbackClips()
    {
        if (bgmClip == null) bgmClip = Resources.Load<AudioClip>("Audio/Dungeon_music_3");
        if (jumpClip == null) jumpClip = Resources.Load<AudioClip>("Audio/JumpWhoosh");
        if (dashClip == null) dashClip = Resources.Load<AudioClip>("Audio/Dash");
        if (maceHitClip == null) maceHitClip = Resources.Load<AudioClip>("Audio/MaceHit");
        if (playerHitClip == null) playerHitClip = Resources.Load<AudioClip>("Audio/PlayerHit");
        if (playerDeathClip == null) playerDeathClip = Resources.Load<AudioClip>("Audio/PlayerDeath");
        if (potionClip == null) potionClip = Resources.Load<AudioClip>("Audio/Potion");
        if (checkpointClip == null) checkpointClip = Resources.Load<AudioClip>("Audio/Checkpoint");
    }
    private void PrepareSources()
    {
        if (bgmSource == null) bgmSource = gameObject.AddComponent<AudioSource>();
        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
        bgmSource.playOnAwake = false;
        bgmSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
    }

    private void OnValidate()
    {
        ApplyVolumes();
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MasterVolumeKey, masterVolume);
        ApplyVolumes();
    }

    public void SetBgmVolume(float value)
    {
        bgmVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(BgmVolumeKey, bgmVolume);
        ApplyVolumes();
    }

    public void SetSfxVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolumeKey, sfxVolume);
        ApplyVolumes();
    }

    private void LoadVolumes()
    {
        masterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, masterVolume);
        bgmVolume = PlayerPrefs.GetFloat(BgmVolumeKey, bgmVolume);
        sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, sfxVolume);
    }

    private void ApplyVolumes()
    {
        if (bgmSource != null) bgmSource.volume = masterVolume * bgmVolume;
        if (sfxSource != null) sfxSource.volume = masterVolume * sfxVolume;
    }

    public void PlayBgm()
    {
        if (bgmSource == null || bgmClip == null)
            return;

        if (_bgmLoopCoroutine != null)
            StopCoroutine(_bgmLoopCoroutine);

        _bgmLoopCoroutine = StartCoroutine(BgmLoopRoutine());
    }

    public void StopBgm()
    {
        if (_bgmLoopCoroutine != null)
        {
            StopCoroutine(_bgmLoopCoroutine);
            _bgmLoopCoroutine = null;
        }

        if (bgmSource != null)
            bgmSource.Stop();
    }

    private IEnumerator BgmLoopRoutine()
    {
        while (true)
        {
            bgmSource.clip = bgmClip;
            bgmSource.Play();
            yield return new WaitForSecondsRealtime(bgmClip.length);
            bgmSource.Stop();
            yield return new WaitForSecondsRealtime(bgmRepeatDelay);
        }
    }

    private void PlaySfx(AudioClip clip)
    {
        if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
    }

    public static void PlayJump() => Instance?.PlaySfx(Instance.jumpClip);
    public static void PlayDash() => Instance?.PlaySfx(Instance.dashClip);
    public static void PlayMaceHit() => Instance?.PlaySfx(Instance.maceHitClip);
    public static void PlayPlayerHit() => Instance?.PlaySfx(Instance.playerHitClip);
    public static void PlayPlayerDeath() => Instance?.PlaySfx(Instance.playerDeathClip);
    public static void PlayPotion() => Instance?.PlaySfx(Instance.potionClip);
    public static void PlayCheckpoint() => Instance?.PlaySfx(Instance.checkpointClip);
}

