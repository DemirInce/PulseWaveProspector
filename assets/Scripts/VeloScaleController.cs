using UnityEngine;

public class VeloScaleController : MonoBehaviour
{
    private LineOfSight LOS;

    [SerializeField] private float maxRadius = 60f;
    [SerializeField] private float accelerationTime = 2f;
    [SerializeField] private float decaySpeed = 1.5f;

    private float accelTimer = 0f;

    void Awake()
    {
        LOS = GetComponent<LineOfSight>();
    }

    void Update()
    {
        ShipController ship = GetComponentInParent<ShipController>();
        bool accelerating = ship.currentThrust > 0f;

        if (accelerating)
        {
            accelTimer += Time.deltaTime;
        }
        else
        {
            accelTimer -= decaySpeed * Time.deltaTime;
        }

        accelTimer = Mathf.Clamp(accelTimer, 0f, accelerationTime);

        float t = accelTimer / accelerationTime;

        LOS.viewRadius = Mathf.Lerp(
            GameManager.Instance.view_radius,
            maxRadius,
            t
        );
    }
}