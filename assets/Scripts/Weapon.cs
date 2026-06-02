using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    public int MaxAmmo = 100;
    public int ammo = 0;
    public bool infAmmo = false;
    public abstract void SetFiring(bool firing);
}
