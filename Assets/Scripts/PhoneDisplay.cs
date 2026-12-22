
using TMPro;
using UnityEngine;

public class PhoneDisplay : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI ammoText;

    public PlayerHealth playerHealth;
    public WeaponController weaponController;

    private void Update()
    {
        if (playerHealth != null && healthText != null)
        {
            healthText.text = "HP: " +
                playerHealth.CurrentHealth + " / " +
                playerHealth.maxHealth;
        }

        if (weaponController != null && ammoText != null)
        {
            ammoText.text = "AMMO: " +
                weaponController.CurrentAmmo + " / " +
                weaponController.CurrentReserveAmmo;
        }
    }
}
