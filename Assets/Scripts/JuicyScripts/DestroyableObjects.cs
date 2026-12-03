using System;
using UnityEngine;

public class DestroyableObjects : MonoBehaviour, IDamageable
{
    [SerializeField] private ParticleSystem particleSystem;
    [SerializeField] int hitsNeeded;
    public int OnDamage(int damage)
    {
        hitsNeeded -= damage;
        if(hitsNeeded  <= 0)
        {
            ParticleSystem destroyedFurniture = Instantiate(particleSystem, transform.position, Quaternion.identity);
            destroyedFurniture.Play();
            Destroy(gameObject);
            return 1;
        }

        return 0;
    }
}
