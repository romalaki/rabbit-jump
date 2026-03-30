using UnityEngine;

public class Clean : MonoBehaviour
{
    private Transform cam;

    private void Start()
    {
        cam = Camera.main.transform;
    }

    private void Update()
    {
        if (transform.position.y < cam.position.y - 5f)
        {
            Destroy(gameObject);
        }
    }
}
