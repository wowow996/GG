using UnityEngine;
using UnityEngine.SceneManagement;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private GameObject activatedVisual;

    private bool _isActivated;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isActivated || !other.CompareTag("Player"))
            return;

        _isActivated = true;
        Vector3 respawnPosition = respawnPoint != null ? respawnPoint.position : transform.position;
        CheckpointData.Set(SceneManager.GetActiveScene().name, respawnPosition);

        if (activatedVisual != null)
            activatedVisual.SetActive(true);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 position = respawnPoint != null ? respawnPoint.position : transform.position;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(position, 0.35f);
    }
}

public static class CheckpointData
{
    private static string _sceneName;
    private static Vector3 _respawnPosition;
    private static bool _hasCheckpoint;
    private static int _deathCount;

    public static bool HasCheckpointForCurrentScene =>
        _hasCheckpoint && _sceneName == SceneManager.GetActiveScene().name;

    public static void Set(string sceneName, Vector3 respawnPosition)
    {
        bool isSameCheckpoint = _hasCheckpoint
                                && _sceneName == sceneName
                                && Vector3.SqrMagnitude(_respawnPosition - respawnPosition) < 0.01f;

        _sceneName = sceneName;
        _respawnPosition = respawnPosition;
        _hasCheckpoint = true;

        if (!isSameCheckpoint)
            _deathCount = 0;
    }

    public static bool CanRespawnAfterDeath(int deathLimit)
    {
        if (!HasCheckpointForCurrentScene)
            return false;

        _deathCount++;
        return _deathCount < Mathf.Max(1, deathLimit);
    }

    public static void ApplyToPlayer(Transform player)
    {
        if (player != null && HasCheckpointForCurrentScene)
            player.position = _respawnPosition;
    }

    public static void Clear()
    {
        _sceneName = null;
        _respawnPosition = Vector3.zero;
        _hasCheckpoint = false;
        _deathCount = 0;
    }
}

