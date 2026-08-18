using UnityEngine;

public class ColseUI : MonoBehaviour
{
    public GameObject soldOutOverlay;
    public void Close()
    {
        GameObject g = Instantiate(soldOutOverlay);
        g.transform.SetParent(transform);
    }
}

