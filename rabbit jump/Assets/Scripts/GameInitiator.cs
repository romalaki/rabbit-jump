using UnityEngine;
using UnityEngine.SceneManagement;

public class GameInitiator : MonoBehaviour
{
    [SerializeField] private Camera _cam;
    [SerializeField] private Canvas _canvas;


    void Start()
    {
        BindObjects();

        SceneManager.LoadScene("Menu");
    }

    private void BindObjects()
    {
        _cam = Instantiate(_cam);

        _canvas = Instantiate(_canvas);
    }
}
