using UdonSharp;
using UnityEngine;

public class DestructiveProjectile : UdonSharpBehaviour
{
    public float ExplosionForce = 500f;
    public float ExplosionRadius = 5f;

    public void OnCollisionEnter(Collision other)
    {
        DestructibleBlock destructible = other.gameObject.GetComponent<DestructibleBlock>();
        if (destructible != null)
        {
            destructible.TriggerDestruction();
        }

        if (other.rigidbody != null)
        {
            other.rigidbody.AddExplosionForce(ExplosionForce, transform.position, ExplosionRadius);
        }

        Destroy(gameObject);
    }
}
