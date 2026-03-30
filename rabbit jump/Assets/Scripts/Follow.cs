using UnityEngine;

public class Follow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smooth = 5f;

    private float highestY;

    private void Start()
    {
        highestY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (target.position.y > highestY)
            highestY = target.position.y;

        Vector3 newPos = new Vector3(
            transform.position.x,
            Mathf.Lerp(transform.position.y, highestY, smooth * Time.deltaTime),
            transform.position.z);

        transform.position = newPos;
    }
}
