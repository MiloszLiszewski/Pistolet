
using UnityEngine;

public enum WeaponFireType
{
    Single,
    Automatic,
    Burst,
    Shotgun,
    Energy
}

[CreateAssetMenu(
    fileName = "NewWeaponData",
    menuName = "Weapons/Weapon Data"
)]
public class WeaponData : ScriptableObject
{
    [Header("Podstawowe informacje")]
    public string weaponName;
    public GameObject weaponPrefab;
    public WeaponFireType fireType;

    [Header("Obrażenia i zasięg")]
    public float damage = 10f;
    public float maxDistance = 100f;

    [Header("Amunicja")]
    public int magazineSize = 12;
    public int reserveAmmo = 60;
    public float reloadTime = 1.5f;

    [Header("Szybkostrzelność")]
    public float fireCooldown = 0.5f;

    [Header("Pociski")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 30f;

    [Header("Strzelba")]
    public int pelletsPerShot = 8;
    public float spreadAngle = 5f;

    [Header("Strzelanie seriami")]
    public int burstShotCount = 3;
    public float burstShotInterval = 0.08f;
}

