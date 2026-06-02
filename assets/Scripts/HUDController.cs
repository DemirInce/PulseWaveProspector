using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public GameObject player;

    public GameObject healthBar;
    public GameObject ammoBar;
    public GameObject fuelBar;

    public GameObject energyBar;

    private Slider healthSlider;
    private Slider ammoSlider;
    private Slider fuelSlider;

    private ShipController ship;

    void Awake()
    {
        healthSlider = healthBar.GetComponentInChildren<Slider>();
        ammoSlider = ammoBar.GetComponentInChildren<Slider>();
        fuelSlider = fuelBar.GetComponentInChildren<Slider>();
    }

    void Update()
    {
        if (ship == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            ship = player.GetComponent<ShipController>();
            player.GetComponent<PulseScan>().energyBar = energyBar;
        }

        healthSlider.value = ship.health / ship.effectiveMaxHealth;
        
        Transform playerRoot = player.transform.root;
        Weapon gun = playerRoot.GetComponentInChildren<Weapon>();
        
        int ammo_value = (int)((float)gun.ammo / gun.MaxAmmo * 17);
        if (ammo_value == 0 && gun.ammo != 0) ammo_value = 1;
        ammoSlider.value = ammo_value;

        fuelSlider.value = ship.fuel;
    }
}
