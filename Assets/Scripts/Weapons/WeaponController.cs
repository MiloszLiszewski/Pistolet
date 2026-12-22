
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    [Header("Konfiguracja broni")]
    public List<WeaponData> weapons = new List<WeaponData>();

    [Header("Elementy gracza")]
    public Camera playerCamera;
    public Transform weaponHolder;

    [Header("Efekty")]
public AudioSource shotAudio;
public AudioSource reloadAudio;
public ParticleSystem muzzleFlash;

    private GameObject currentWeaponObject;
    private WeaponData currentWeaponData;

    private Transform currentMuzzle;
    private GameObject currentBulletPrefab;
    private float nextFireTime;
    private int currentAmmo;
    private int currentReserveAmmo;
    public int CurrentAmmo => currentAmmo;
    public int CurrentReserveAmmo => currentReserveAmmo;
    private bool isReloading;
    private Vector3 weaponHolderStartPosition;
    private Quaternion weaponHolderStartRotation;

    [Header("Animacja przeładowania")]
public Vector3 reloadPositionOffset = new Vector3(0f, 0f, 0f);
public Vector3 reloadRotationOffset = new Vector3(0f, 0f, -90f);

public float reloadDownDuration = 0.25f;
public float reloadHoldDuration = 0.5f;
public float reloadReturnDuration = 0.3f;
private Coroutine reloadCoroutine;
    void Start()
    {
        weaponHolderStartPosition = weaponHolder.localPosition;
        weaponHolderStartRotation = weaponHolder.localRotation;
        if (weapons.Count > 0)
            SwitchWeapon(0);
    }

    
void Update()
{
    HandleWeaponSwitching();

    if (Keyboard.current != null &&
    Keyboard.current.rKey.wasPressedThisFrame)
{
    TryReload();
}

    if (Mouse.current == null)
    {
        return;
    }

    if (Mouse.current.leftButton.wasPressedThisFrame)
    {
        Debug.Log("DIAGNOSTYKA: wykryto kliknięcie LPM");

        Debug.Log("WeaponData: " +
            (currentWeaponData != null));

        Debug.Log("Amunicja: " + currentAmmo);

        Debug.Log("Muzzle: " +
            (currentMuzzle != null));

        Debug.Log("Bullet Prefab: " +
            (currentBulletPrefab != null));

        Debug.Log("Player Camera: " +
            (playerCamera != null));
    }

    if (currentWeaponData == null || isReloading)
        return;

    bool firePressed = false;

if (currentWeaponData.fireType == WeaponFireType.Automatic)
{
    firePressed = Mouse.current.leftButton.isPressed;
}
else
{
    firePressed = Mouse.current.leftButton.wasPressedThisFrame;
}

if (firePressed &&
    Time.time >= nextFireTime &&
    currentAmmo > 0)
{
    Shoot();
}
}


    void HandleWeaponSwitching()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SwitchWeapon(0);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SwitchWeapon(1);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            SwitchWeapon(2);

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            SwitchWeapon(3);

        if (Keyboard.current.digit5Key.wasPressedThisFrame)
            SwitchWeapon(4);
    }

    void SwitchWeapon(int index)
    {
        if (index < 0 || index >= weapons.Count)
            return;

        if (weapons[index] == null)
            return;

        if (currentWeaponObject != null)
            Destroy(currentWeaponObject);

        currentWeaponData = weapons[index];

        currentWeaponObject = Instantiate(
            currentWeaponData.weaponPrefab,
            weaponHolder
        );

        currentWeaponObject.transform.localPosition =
            Vector3.zero;

        currentWeaponObject.transform.localRotation =
            Quaternion.identity;

        // Wyszukiwanie Muzzle na dowolnym poziomie hierarchii
currentMuzzle = null;

Transform[] allChildren =
    currentWeaponObject.GetComponentsInChildren<Transform>(true);

foreach (Transform child in allChildren)
{
    if (child.name == "Muzzle")
    {
        currentMuzzle = child;
        break;
    }
}

currentBulletPrefab =
    currentWeaponData.bulletPrefab;

// Wyszukiwanie dźwięku również w dzieciach
shotAudio = currentWeaponObject
    .GetComponentInChildren<AudioSource>(true);

    Transform reloadAudioObject =
    currentWeaponObject.transform.Find("ReloadAudio");

if (reloadAudioObject != null)
{
    reloadAudio = reloadAudioObject.GetComponent<AudioSource>();
}
else
{
    reloadAudio = null;
}

// Wyszukiwanie efektu błysku
muzzleFlash = currentWeaponObject
    .GetComponentInChildren<ParticleSystem>(true);

currentAmmo = currentWeaponData.magazineSize;
currentReserveAmmo = currentWeaponData.reserveAmmo;

Debug.Log("Wybrana broń: " + currentWeaponData.weaponName);
Debug.Log("Wielkość magazynka: " + currentWeaponData.magazineSize);
Debug.Log("Aktualna amunicja: " + currentAmmo);

nextFireTime = 0f;
    }

    
void Shoot()
{
    Debug.Log("SHOOT: rozpoczęcie");
    Debug.Log("TYP BRONI: " + currentWeaponData.fireType);
Debug.Log("LICZBA ŚRUTÓW: " + currentWeaponData.pelletsPerShot);
    if (currentBulletPrefab == null)
    {
        Debug.LogError("SHOOT: brak Bullet Prefab");
        return;
    }

    if (currentMuzzle == null)
    {
        Debug.LogError("SHOOT: nie znaleziono Muzzle");
        return;
    }

    if (playerCamera == null)
    {
        Debug.LogError("SHOOT: brak Player Camera");
        return;
    }

    Debug.Log("SHOOT: wszystkie wymagane elementy znalezione");

    Ray ray = playerCamera.ViewportPointToRay(
        new Vector3(0.5f, 0.5f, 0f)
    );

    Vector3 targetPoint;

    if (Physics.Raycast(ray, out RaycastHit hit,
        currentWeaponData.maxDistance))
        targetPoint = hit.point;
    else
        targetPoint = ray.GetPoint(currentWeaponData.maxDistance);

    Vector3 direction =
        (targetPoint - currentMuzzle.position).normalized;

    if (shotAudio != null)
        shotAudio.Play();

    if (muzzleFlash != null)
        muzzleFlash.Play();


    if (currentWeaponData.fireType == WeaponFireType.Shotgun)
{Debug.Log("SHOTGUN: liczba śrutów = " +
    currentWeaponData.pelletsPerShot);
    // Wystrzelenie kilku śrutów jednocześnie
    List<GameObject> pellets = new List<GameObject>();

for (int i = 0; i < currentWeaponData.pelletsPerShot; i++)
{
    Vector3 spreadDirection = GetSpreadDirection(
        direction,
        currentWeaponData.spreadAngle
    );

    GameObject newPellet = CreateBullet(spreadDirection);

    Collider newCollider = newPellet.GetComponent<Collider>();

    foreach (GameObject previousPellet in pellets)
    {
        Collider previousCollider =
            previousPellet.GetComponent<Collider>();

        if (newCollider != null && previousCollider != null)
        {
            Physics.IgnoreCollision(newCollider, previousCollider);
        }
    }

    pellets.Add(newPellet);
}
    
}
else
{
    // Standardowy pojedynczy pocisk
    CreateBullet(direction);
}

currentAmmo--;
nextFireTime = Time.time + currentWeaponData.fireCooldown;

Debug.Log("SHOOT: strzał wykonany, amunicja: " + currentAmmo);
}

Vector3 GetSpreadDirection(Vector3 direction, float spreadAngle)
{
    float randomX = Random.Range(-spreadAngle, spreadAngle);
    float randomY = Random.Range(-spreadAngle, spreadAngle);

    Quaternion spreadRotation = Quaternion.Euler(
        randomY,
        randomX,
        0f
    );

    return spreadRotation * direction;
}


GameObject CreateBullet(Vector3 direction)
{
    GameObject bullet = Instantiate(
        currentBulletPrefab,
        currentMuzzle.position,
        Quaternion.LookRotation(direction)
    );

    // Przekazanie obrażeń aktualnej broni
    BulletCollision bulletCollision =
        bullet.GetComponent<BulletCollision>();

    EnergyProjectileCollision energyCollision =
    bullet.GetComponent<EnergyProjectileCollision>();

if (energyCollision != null)
{
    energyCollision.damage = currentWeaponData.damage;
}

    if (bulletCollision != null)
    {
        bulletCollision.damage = currentWeaponData.damage;
    }

    Rigidbody rb = bullet.GetComponent<Rigidbody>();

    if (rb != null)
    {
        rb.AddForce(
            direction * currentWeaponData.bulletSpeed,
            ForceMode.VelocityChange
        );
    }

    return bullet;
}




IEnumerator PlayReloadAnimation()
{
    isReloading = true;
    if (reloadAudio != null)
{
    reloadAudio.Play();
}
    Vector3 startPosition = weaponHolderStartPosition;
    Quaternion startRotation = weaponHolderStartRotation;

    Vector3 targetPosition =
        startPosition + reloadPositionOffset;

    Quaternion targetRotation =
        startRotation * Quaternion.Euler(reloadRotationOffset);

    // Opuszczenie i obrót pistoletu
    float elapsed = 0f;

    while (elapsed < reloadDownDuration)
    {
        elapsed += Time.deltaTime;

        float t = Mathf.Clamp01(elapsed / reloadDownDuration);
        t = t * t * (3f - 2f * t);

        weaponHolder.localPosition =
            Vector3.Lerp(startPosition, targetPosition, t);

        weaponHolder.localRotation =
            Quaternion.Slerp(startRotation, targetRotation, t);

        yield return null;
    }

    // Chwila pozostawania w pozycji przeładowania
    weaponHolder.localPosition = targetPosition;
    weaponHolder.localRotation = targetRotation;

    yield return new WaitForSeconds(reloadHoldDuration);

    // Powrót do normalnej pozycji
    elapsed = 0f;

    while (elapsed < reloadReturnDuration)
    {
        elapsed += Time.deltaTime;

        float t = Mathf.Clamp01(elapsed / reloadReturnDuration);
        t = t * t * (3f - 2f * t);

        weaponHolder.localPosition =
            Vector3.Lerp(targetPosition, startPosition, t);

        weaponHolder.localRotation =
            Quaternion.Slerp(targetRotation, startRotation, t);

        yield return null;
    }

    weaponHolder.localPosition = startPosition;
weaponHolder.localRotation = startRotation;

// Obliczenie brakującej amunicji
int missingAmmo =
    currentWeaponData.magazineSize - currentAmmo;

// Nie możemy pobrać więcej amunicji, niż mamy w zapasie
int ammoToLoad =
    Mathf.Min(missingAmmo, currentReserveAmmo);

// Uzupełnienie magazynka
currentAmmo += ammoToLoad;
currentReserveAmmo -= ammoToLoad;

Debug.Log("Przeładowano broń!");
Debug.Log("Amunicja w magazynku: " + currentAmmo);
Debug.Log("Amunicja zapasowa: " + currentReserveAmmo);

isReloading = false;
reloadCoroutine = null;
}
void TryReload()
{
    if (currentWeaponData == null || isReloading)
        return;

    if (currentAmmo >= currentWeaponData.magazineSize)
        return;

    if (currentReserveAmmo <= 0)
        return;

    reloadCoroutine = StartCoroutine(PlayReloadAnimation());
}
}
