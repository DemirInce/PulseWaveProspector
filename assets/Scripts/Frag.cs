using UnityEngine;
using System.Collections;

public class Frag : Weapon
{
    public Transform[] nozzles;
    public GameObject bulletPrefab;

    [Header("Firing")]
    public int shotsPerNozzle = 6;
    public float cooldown = 0.75f;
    public float bulletSpeed = 20f;

    [Header("Spread")]
    public float spreadAngle = 8f;

    private bool canFire = true;

    private void Awake()
    {
        ammo = MaxAmmo;
    }

    public override void SetFiring(bool firing)
    {
        if (firing && canFire)
        {
            Fire();
        }
    }

    void Fire()
    {
        if (ammo <= 0) return;
        if (nozzles.Length == 0) return;

        canFire = false;

        Vector3 shipVelocity =
            GetComponentInParent<ShipController>().velocity;

        Vector3 horizontalVelocity =
            new Vector3(shipVelocity.x, 0f, shipVelocity.z);

        foreach (Transform nozzle in nozzles)
        {
            for (int i = 0; i < shotsPerNozzle; i++)
            {
                Quaternion spreadRotation =
                    nozzle.rotation *
                    Quaternion.Euler(
                        0f,
                        Random.Range(-spreadAngle, spreadAngle),
                        0f
                    );

                GameObject bullet = Instantiate(
                    bulletPrefab,
                    nozzle.position,
                    spreadRotation
                );

                Rigidbody rb = bullet.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    Vector3 forward = spreadRotation * Vector3.forward;

                    forward.y = 0f;
                    forward.Normalize();

                    Vector3 speed =
                        forward * bulletSpeed + horizontalVelocity;

                    rb.linearVelocity =
                        speed.magnitude > bulletSpeed
                        ? speed
                        : forward * bulletSpeed;
                }
            }

            ParticleSystem flash =
                nozzle.GetComponentInChildren<ParticleSystem>();

            if (flash != null)
            {
                flash.Play();
            }
        }

        ammo -= 5;

        if (infAmmo)
            ammo = MaxAmmo;

        StartCoroutine(CooldownRoutine());
    }

    IEnumerator CooldownRoutine()
    {
        yield return new WaitForSeconds(cooldown);
        canFire = true;
    }
}