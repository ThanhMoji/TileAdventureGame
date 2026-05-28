using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingSceneController : MonoBehaviour
{
    [SerializeField] private float minimumLoadingTime = 1.5f;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(minimumLoadingTime);

        SceneManager.LoadSceneAsync("Home");
    }
}