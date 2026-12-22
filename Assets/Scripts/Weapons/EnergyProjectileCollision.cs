
using UnityEngine;

public class EnergyProjectileCollision : MonoBehaviour
{
    [Header("Obrażenia")]
    public float damage = 35f;

    [Header("Efekt trafienia")]
    public GameObject impactPrefab;

    private bool hasHit = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit)
            return;

        ContactPoint contact = collision.contacts[0];

        HandleHit(
            collision.transform,
            contact.point,
            contact.normal
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit || !other.CompareTag("EnemyHitbox"))
            return;

        Vector3 hitPoint = other.ClosestPoint(transform.position);
        Vector3 hitNormal = (hitPoint - transform.position).normalized;

        if (hitNormal.sqrMagnitude < 0.001f)
            hitNormal = -transform.forward;

        HandleHit(other.transform, hitPoint, hitNormal);
    }

    private void HandleHit(
        Transform hitTransform,
        Vector3 hitPoint,
        Vector3 hitNormal)
    {
        if (hasHit)
            return;

        hasHit = true;

        EnemyHealth enemyHealth =
            hitTransform.GetComponentInParent<EnemyHealth>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }

        // Efekt pojawia się po każdym trafieniu
        if (impactPrefab != null)
        {
            GameObject impact = Instantiate(
                impactPrefab,
                hitPoint,
                Quaternion.LookRotation(hitNormal)
            );

            Destroy(impact, 5f);
        }

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        Collider projectileCollider = GetComponent<Collider>();

        if (projectileCollider != null)
            projectileCollider.enabled = false;

        Destroy(gameObject, 0.1f);
    }
}
