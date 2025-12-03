using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DeathScreenManager : MonoBehaviour
{
    public float delay = 3f;

    void Start()
    {
        StartCoroutine(ReturnToVillage());
    }

    IEnumerator ReturnToVillage()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("Village");
    }
}