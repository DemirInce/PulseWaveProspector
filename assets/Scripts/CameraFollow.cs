using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    public float height = 12f;
    public float distance = -10f;

    public float smoothTime = 0.15f;

    public Transform worldCenter;
    public float worldSize = 280f;

    private float xBorder;
    private float yBorder;

    private Vector3 velocity;

    void Start()
    {
        Transform child1 = transform.Find("Darkness Quad");
        child1.gameObject.SetActive(true);

        Transform child2 = transform.Find("Canvas");
        child2.gameObject.SetActive(true);

        xBorder = worldCenter.position.x + (worldSize / 2);
        yBorder = worldCenter.position.y + (worldSize / 2) - distance + 10;
    }

    void LateUpdate()
    {
        if (target == null)
        {
            target = GameObject.FindGameObjectWithTag("Player")?.transform; 
            if (target == null) return;
        }

        Vector3 desiredPosition = new Vector3(
            target.position.x,
            height,
            target.position.z + distance
        );

        // if (Mathf.Abs(desiredPosition.x) <= xBorder && Mathf.Abs(desiredPosition.z) <= yBorder)
        // {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref velocity,
                smoothTime
            );
        // }

        // FIXED rotation — no jitter
        transform.rotation = Quaternion.Euler(60f, 0f, 0f);
    }
}