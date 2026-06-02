using System.Collections;
using UnityEngine;

public class RocketLaunchController : Weapon
{
    public GameObject rocketPrefab;
    public Transform launchPoint;
    public float coolDown = 1f;

    private float coolDownTimer = 0f;

    private void Awake()
    {
        ammo = MaxAmmo;
    }

    private void Update()
    {
        if (coolDownTimer > 0f)
        {
            coolDownTimer -= Time.deltaTime;

            if (coolDownTimer < 0f)
            {
                coolDownTimer = 0f;
            }
        }
    }

    public override void SetFiring(bool firing)
    {
        if (firing && coolDownTimer <= 0f)
        {
            Shoot();
            coolDownTimer = coolDown;
        }
    }

    private void Shoot()
    {
        if (ammo <= 0) return;

        Instantiate(
            rocketPrefab,
            launchPoint.position,
            launchPoint.rotation
        );

        if (!infAmmo)
        {
            ammo -= 10;
        }
    }
}