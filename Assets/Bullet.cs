using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float damage = 250f;

    public float Damage => damage;

    public void SetDamage(float value)
    {
        damage = Mathf.Max(0f, value);
    }
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private float mass = 18f;
    [SerializeField] private float gravityMultiplier = 3.2f;
    [SerializeField] private float bounciness = 0.12f;
    [SerializeField] private GameObject hitEffect;

    private Rigidbody rb;
    private readonly HashSet<Enemy> damagedEnemies = new HashSet<Enemy>();

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = mass;
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.None;
        rb.drag = 0.15f;
        rb.angularDrag = 0.35f;

        SphereCollider col = GetComponent<SphereCollider>();
        col.isTrigger = false;
        col.radius = 0.15f;
        col.material = CreateBounceMaterial();
    }

    void FixedUpdate()
    {
        if (rb == null || gravityMultiplier <= 1f)
            return;

        rb.AddForce(Physics.gravity * (gravityMultiplier - 1f), ForceMode.Acceleration);
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    PhysicMaterial CreateBounceMaterial()
    {
        return new PhysicMaterial("BulletHeavy")
        {
            bounciness = bounciness,
            bounceCombine = PhysicMaterialCombine.Minimum,
            dynamicFriction = 0.7f,
            staticFriction = 0.75f,
            frictionCombine = PhysicMaterialCombine.Average
        };
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.GetComponentInParent<PlayerController>() != null)
            return;

        Enemy enemy = collision.collider.GetComponentInParent<Enemy>();
        if (enemy == null || !damagedEnemies.Add(enemy))
            return;

        enemy.TakeDamage(damage);
        SpawnHitEffect();
    }

    void SpawnHitEffect()
    {
        if (hitEffect != null)
            Instantiate(hitEffect, transform.position, Quaternion.identity);
    }
}
