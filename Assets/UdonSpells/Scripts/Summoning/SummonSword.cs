using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class SummonSword : UdonSharpBehaviour
{
    public GameObject SwordPrefab;

    [Tooltip("A child transform used for attachment, usually a hand anchor.")]
    public Transform HandTarget;

    private GameObject _spawnedSword;

    public override void Interact()
    {
        VRCPlayerApi localPlayer = Networking.LocalPlayer;
        if (localPlayer == null || _spawnedSword != null || SwordPrefab == null || HandTarget == null)
        {
            return;
        }

        _spawnedSword = VRCInstantiate(SwordPrefab);
        Networking.SetOwner(localPlayer, _spawnedSword);

        _spawnedSword.transform.SetParent(HandTarget, false);
        _spawnedSword.transform.localPosition = Vector3.zero;
        _spawnedSword.transform.localRotation = Quaternion.identity;
    }
}
