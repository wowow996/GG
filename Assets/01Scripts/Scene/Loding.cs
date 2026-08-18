using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loding : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(LoadScene());
    }

    IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("01Tutorial");
    }
}

