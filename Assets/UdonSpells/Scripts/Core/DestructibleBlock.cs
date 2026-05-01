using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class DestructibleBlock : UdonSharpBehaviour
{
    [Tooltip("Prefab of fragmented pieces to spawn.")]
    public GameObject FallApartPrefab;

    // Called by weapon scripts on hit (projectile or sword).
    public void TriggerDestruction()
    {
        if (FallApartPrefab != null)
        {
            GameObject effect = VRCInstantiate(FallApartPrefab);
            effect.transform.position = transform.position;
            effect.transform.rotation = transform.rotation;
        }

        gameObject.SetActive(false);
    }
}
