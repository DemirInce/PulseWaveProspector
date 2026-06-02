using UnityEngine;
using PolygonArsenal;
using System.Collections;
using System.Collections.Generic;

public class Laser : Weapon
{
    public PolygonBeamStatic mainBeam;
    public List<PolygonBeamStatic> subBeams;

    public float length = 60f;
    public float speed = 10f;

    private float maxLength = 5f;

    public int ammoRate = 10;
    private float ammoDrainAccumulator = 0f;

    public float damage = 5000f;

    private bool isFiring = false;
    private Coroutine firingRoutine;

    private void Awake()
    {
        ammo = MaxAmmo;

        maxLength = subBeams[0].beamLength;

        mainBeam.beamLength = length;

        StopShootingImmediate();
    }

    public override void SetFiring(bool firing)
    {
        if (firing)
        {
            if (!isFiring && ammo > 0)
            {
                isFiring = true;

                if (firingRoutine != null)
                    StopCoroutine(firingRoutine);

                firingRoutine = StartCoroutine(StartShooting());

                StartCoroutine(Shooting());
            }
        }
        else
        {
            StopShootingImmediate();
        }
    }

    IEnumerator StartShooting()
    {
        mainBeam.enabled = false;

        foreach (var beam in subBeams)
        {
            beam.enabled = true;
            beam.beamLength = 0;
        }

        float currentLength = 0f;

        while (currentLength < maxLength)
        {
            if (!isFiring)
                yield break;

            currentLength += speed * Time.deltaTime;

            foreach (var beam in subBeams)
            {
                beam.beamLength = currentLength;
            }

            yield return null;
        }

        if (isFiring)
        {
            mainBeam.enabled = true;
        }
    }

    private void StopShootingImmediate()
    {
        isFiring = false;

        if (firingRoutine != null)
        {
            StopCoroutine(firingRoutine);
            firingRoutine = null;
        }

        mainBeam.enabled = false;

        foreach (var beam in subBeams)
        {
            beam.beamLength = 0;
            beam.enabled = false;
        }
    }

    IEnumerator Shooting()
    {
        while (isFiring)
        {
            if (mainBeam.enabled == true)
            {
                if (!infAmmo)
                {
                    ammoDrainAccumulator += ammoRate * Time.deltaTime;

                    int ammoToRemove = Mathf.FloorToInt(ammoDrainAccumulator);

                    if (ammoToRemove > 0)
                    {
                        ammo -= ammoToRemove;
                        ammoDrainAccumulator -= ammoToRemove;
                    }                
                }

                RaycastHit hit;

                if (Physics.Raycast(
                    transform.position,
                    transform.forward,
                    out hit,
                    length))
                {
                    GameObject obj = hit.collider.gameObject;

                    if (obj.CompareTag("Enemy") || obj.CompareTag("Player"))
                    {
                        ShipController ship = obj.GetComponentInParent<ShipController>();
                        ship.TakeDamage(damage * Time.deltaTime);
                    }
                }

                if (ammo <= 0)
                {
                    ammo = 0;
                    StopShootingImmediate();
                    yield break;
                }

            }

            yield return null;
        }
    }
}