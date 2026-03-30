using UnityEngine;

public class Resume : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuUI;
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);
    }
}
