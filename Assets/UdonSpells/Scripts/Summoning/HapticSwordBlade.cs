using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class HapticSwordBlade : UdonSharpBehaviour
{
    [Range(0f, 1f)]
    public float HapticStrength = 0.5f;

    [Min(0f)]
    public float HapticDuration = 0.1f;

    [Range(0f, 1f)]
    public float HapticFrequency = 0.05f;

    public VRC_Pickup.PickupHand HeldInHand = VRC_Pickup.PickupHand.Right;

    public void OnCollisionEnter(Collision other)
    {
        VRCPlayerApi localPlayer = Networking.LocalPlayer;
        if (localPlayer != null && Networking.IsOwner(localPlayer, transform.root.gameObject))
        {
            VRCPlayerApi.TrackingDataType handType = HeldInHand == VRC_Pickup.PickupHand.Left
                ? VRCPlayerApi.TrackingDataType.LeftHand
                : VRCPlayerApi.TrackingDataType.RightHand;

            localPlayer.PlayHapticEventInHand(
                handType == VRCPlayerApi.TrackingDataType.LeftHand
                    ? VRC_Pickup.PickupHand.Left
                    : VRC_Pickup.PickupHand.Right,
                HapticDuration,
                HapticStrength,
                HapticFrequency
            );
        }

        DestructibleBlock destructible = other.gameObject.GetComponent<DestructibleBlock>();
        if (destructible != null)
        {
            destructible.TriggerDestruction();
        }
    }
}
