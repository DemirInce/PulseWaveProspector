using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RocketController : MonoBehaviour
{
    public float lifetime = 5f;
    public float damage = 5f;
    public GameObject explosion;

    [Header("Guidance")]
    public float sightRange = 30f;
    public float sightDegree = 45f;
    public float rocketSpeed = 60f;
    public float turnStrength = 6f;
    public LayerMask sightMask = ~0;

    private float timeAlive = 0f;
    private Rigidbody rb;
    private Transform target;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    private void Start()
    {
        rb.linearVelocity = transform.forward * rocketSpeed;
    }

    private void Update()
    {
        timeAlive += Time.deltaTime;

        if (timeAlive >= lifetime)
        {
            Explode();
            return;
        }

        FindTarget();
    }

    private void FixedUpdate()
    {
        if (target != null)
        {
            Vector3 desiredDirection =
                (target.position - transform.position).normalized;

            Vector3 newDirection = Vector3.RotateTowards(
                transform.forward,
                desiredDirection,
                turnStrength * Time.fixedDeltaTime,
                0f
            );

            transform.rotation = Quaternion.LookRotation(newDirection);
        }

        Vector3 desiredVelocity = transform.forward * rocketSpeed;

        Vector3 currentVelocity = rb.linearVelocity;

        Vector3 steering =
            (desiredVelocity - currentVelocity) * turnStrength;

        rb.AddForce(steering, ForceMode.Acceleration);
    }

    private void FindTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, sightRange, sightMask);

        Transform bestTarget = null;
        float bestAngle = sightDegree * 0.5f;;

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Enemy"))
                continue;


            Vector3 directionToTarget = hit.transform.position - transform.position;
            float angle = Vector3.Angle(transform.forward, directionToTarget);

            if (angle <= sightDegree * 0.5f && angle < bestAngle)
            {
                bestAngle = angle;
                bestTarget = hit.transform;
            }
        }

        target = bestTarget;
    }

    private void Explode()
    {
        Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other) return;

        if (!other.CompareTag("Player") &&
            !other.CompareTag("Rock") &&
            !other.CompareTag("Enemy") &&
            !other.CompareTag("Box"))
            return;

        if (timeAlive < 0.03f || (timeAlive < 0.1f && other.CompareTag("Player")))
            return;

        if (other.CompareTag("Enemy") || other.CompareTag("Player"))
        {
            ShipController ship = other.GetComponentInParent<ShipController>();
            ship?.TakeDamage(damage);
        }

        Explode();
    }
}