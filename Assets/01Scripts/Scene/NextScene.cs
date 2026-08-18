using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "02Chapter";

    private bool _isLoading;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isLoading || !other.CompareTag("Player"))
            return;

        _isLoading = true;
        SceneManager.LoadScene(nextSceneName);
    }
}

