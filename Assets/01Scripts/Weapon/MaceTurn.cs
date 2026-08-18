using UnityEngine;

public class MaceTurn : MonoBehaviour
{
    [SerializeField] private float speed = 300f;

    void Update()
    {
        transform.Rotate(0, 0, speed * Time.deltaTime);
    }
}

