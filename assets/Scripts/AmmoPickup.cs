using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public int value = 20;

    public float lifetime = 60;
    private float timeAlive = 0;

    public ParticleSystem ammoEffect;

    void Update()
    {
        timeAlive += Time.deltaTime;
        if(timeAlive >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && timeAlive > 1f)
        {
            Transform playerRoot = other.transform.root;
            Weapon gun = playerRoot.GetComponentInChildren<Weapon>();

            if (gun.ammo < gun.MaxAmmo)
            {
                int effectiveValue = (int)(value * (2f - GameManager.Instance.difficulty_multipler));
                gun.ammo = gun.ammo < gun.MaxAmmo - effectiveValue ? gun.ammo + effectiveValue : gun.MaxAmmo;

                Instantiate(ammoEffect, transform.position, Quaternion.Euler(0f, 0f, 0f));
                
                Destroy(gameObject);
            }
        } 
    }
}
