using UnityEngine;

public class PushX : MonoBehaviour
{
    private void Update()
    {
        if (transform.parent == null) return;

        gameObject.SetActive(transform.parent.gameObject.activeInHierarchy);
    }
}

