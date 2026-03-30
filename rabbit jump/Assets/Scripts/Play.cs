using UnityEngine;

public class Play : MonoBehaviour
{
    [SerializeField] private string sceneName;

    public void PlayGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}
