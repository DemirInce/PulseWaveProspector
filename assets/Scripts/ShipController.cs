using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ShipController : MonoBehaviour
{
    public enum Type
    {
        Player = 0,
        Heavy1 = 1,
        Heavy2 = 2,
        Light = 3,
        Med1 = 4,
        Med2 = 5,
        Med3 = 6
    }

    public Type type;

    [Header("Movement")]
    public float acceleration = 15f;
    public float drag = 5f;
    public float rotationSpeed = 8f;
    public float fixedY = 0f;

    [Header("Thruster")]
    public ParticleSystem[] thrusterParticles;
    public int maxFuel = 17;
    public bool infFuel = false;
    public int fuel;

    [Header("Health")]
    public float maxHealth = 100f;
    public float effectiveMaxHealth;
    public float health;
    public ParticleSystem explosionPrefab;
    public bool dead = false;
    public bool infHealth = false;

    private int nextThresholdIndex = 0;
    private float[] thresholds;

    private DamageEffects dmgEffects;

    private CharacterController controller;

    private DropSpawner spawner;

    public Vector3 velocity;
    public float currentThrust;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        dmgEffects = GetComponent<DamageEffects>();
        spawner = GetComponent<DropSpawner>();

        if (GetComponent<EnemyController>() != null)
        {
            effectiveMaxHealth = maxHealth * GameManager.Instance.difficulty_multipler;
        } else if (GetComponent<PlayerController>() != null)
        {
            effectiveMaxHealth = maxHealth * (2f - GameManager.Instance.difficulty_multipler);
        } else
        {
            effectiveMaxHealth = maxHealth;
        }

        health = effectiveMaxHealth;
        fuel = maxFuel;

        thresholds = new float[5];
        for (int i = 0; i < 5; i++)
        {
            thresholds[i] = effectiveMaxHealth * (5 - i) / 6f;
        }
    }

    public void ApplyThrust(float thrust)
    {
        currentThrust = thrust;

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        velocity += forward * thrust * acceleration * Time.deltaTime;
    }

    public void ApplyDrag()
    {
        Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
        horizontal = Vector3.Lerp(horizontal, Vector3.zero, drag * Time.deltaTime);

        velocity = new Vector3(horizontal.x, 0f, horizontal.z);
    }

    public void Move()
    {
        controller.Move(velocity * Time.deltaTime);

        Vector3 pos = transform.position;
        pos.y = fixedY;
        transform.position = pos;
    }

    public void RotateTowards(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * 360f * Time.deltaTime
        );
    }

    public void UpdateThruster()
    {
        if (thrusterParticles == null || thrusterParticles.Length == 0) return;

        bool shouldPlay = currentThrust > 0.1f;

        foreach (var ps in thrusterParticles)
        {
            if (ps == null) continue;

            if (shouldPlay)
            {
                if (!ps.isPlaying)
                    ps.Play();
            }
            else
            {
                if (ps.isPlaying)
                    ps.Stop();
            }
        }
    }

    public void Tick()
    {
        ApplyDrag();
        Move();
        UpdateThruster();
        ManageEffects();

        if (velocity.sqrMagnitude < 0.1 * 0.1) velocity = Vector3.zero;
        if (infFuel) fuel = maxFuel;
        if (infHealth) health = effectiveMaxHealth;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0f && !dead)
        {
            Die();
        }
    }

    private void ManageEffects()
    {
        while (nextThresholdIndex < thresholds.Length &&
            health <= thresholds[nextThresholdIndex])
        {
            if (dmgEffects != null)
                dmgEffects.SpawnEffect();

            nextThresholdIndex++;
        }

        while (nextThresholdIndex > 0 &&
            health > thresholds[nextThresholdIndex - 1])
        {
            nextThresholdIndex--;

            if (dmgEffects != null)
                dmgEffects.RemoveEffect();
        }
    }

    private void Die()
    {
        dead = true;
        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        spawner?.SpawnDrops(maxHealth);

        if (type != Type.Player)
        {
            GameManager.Instance.Kills.Add((int)type);
            gameObject.SetActive(false);
        } else
        {
            for (int i=0;i<5;i++)
            {
                dmgEffects.RemoveEffect();
            }

            currentThrust = 0;
            velocity = Vector3.zero;
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<PlayerController>().forzen = true;
            GetComponentInChildren<Weapon>().enabled = false;
            GameManager.Instance.FinishGame();
        }
    }
}