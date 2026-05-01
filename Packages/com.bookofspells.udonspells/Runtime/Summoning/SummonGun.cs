using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class SummonGun : UdonSharpBehaviour
{
    public GameObject GunPrefab;

    [Tooltip("A child transform used for attachment, usually a hand anchor.")]
    public Transform HandTarget;

    private GameObject _spawnedGun;

    public override void Interact()
    {
        VRCPlayerApi localPlayer = Networking.LocalPlayer;
        if (localPlayer == null || _spawnedGun != null || GunPrefab == null || HandTarget == null)
        {
            return;
        }

        _spawnedGun = VRCInstantiate(GunPrefab);
        Networking.SetOwner(localPlayer, _spawnedGun);

        _spawnedGun.transform.SetParent(HandTarget, false);
        _spawnedGun.transform.localPosition = Vector3.zero;
        _spawnedGun.transform.localRotation = Quaternion.identity;
    }
}
