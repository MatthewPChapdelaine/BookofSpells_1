***The Great Tome of Udon: A Grimoire of Arcane Scripting***

**The First Page**

I need to formalize my Udon Toolset. I have Teleportation Doors and Object Spinners so far. I don't need CoPilot to implement those. Once I know where to find my master copies(likely on GitHub) I can download copies to use in all my Worlds.

***The Great Tome of Udon: A Grimoire of Arcane Scripting.*** 

Every Udon Script is a Spell.

"Summon Gun" or "Summon Sword" would be neat Spells. That would require adding Physics and Object Destructibility to my World. Shoot or Slash blocks, and they fall apart/explode. I could make the Controller vibrate when your Sword hits a block. Adding Physics would also allow for Blocks and Orbs that you could push/pull.

# The Edicts of the Archmage: A Formal Decree on Scripted Sorcery

## The Sacred Purpose

The primary goal is to formalize the Udon Toolset into a "**Magical Grimoire**" where every script is treated as a "**Spell**." This master toolset shall reside within a repository of ancient lore (likely GitHub) to allow for swift duplication and implementation across all Virtual Worlds.

## Spells Already Woven into the Fabric

* **The Sigil of Immediate Passage** (Teleportation Doors)  
* **The Whorl of Perpetual Motion** (Object Spinners)

## Future Incantations and Arcane Requirements

* **The Arcane Conjuration:** Spells to summon artifacts such as a "**Summon Gun**" or "**Summon Sword**."  
* **The Laws of World Physics:** Implementing gravity, mass, and force to allow for blocks and orbs that can be **pushed or pulled**.  
* **The Destructibility Rune:** Adding the ability to strike or pierce blocks so they **shatter and disperse** upon impact.  
* **The Haptic Resonance:** **Controller vibration** when weapons (such as the Conjured Sword) strike an object, granting tactile feedback to the initiated.

## The Arcane Compendium: Udon Spells

This section details the Udon scripts, or "**Spells**," currently implemented or planned for the Toolset, transcribed in the ancient tongue of UdonSharp.

### Essential Weaves: The Destructible Block Enchantment (DestructibleBlock.cs)

**Purpose:** This foundational component is required for the Summon Spells, enabling target objects to be destroyed upon impact by the spell's effect.

```c#
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class DestructibleBlock : UdonSharpBehaviour
{
    public GameObject FallApartPrefab; // Prefab of fragmented pieces to spawn
    
    // This function is called by weapon scripts on hit (Summon Gun projectile or Summon Sword blade)
    public void TriggerDestruction()
    {
        // 1. Spawn a visual/physical destruction effect (e.g., fractured pieces)
        if (FallApartPrefab != null)
        {
            // Note: Use VRCInstantiate for networked object spawning if necessary
            VRC.SDKBase.VRCInstantiate(FallApartPrefab).transform.position = transform.position;
        }

        // 2. Hide or destroy the original block
        // Note: For networked scenes, ensure ownership is taken before setting active state or destroying
        gameObject.SetActive(false); 
    }
}
```

### I. The Sigil of Immediate Passage (TeleportationDoor.cs)

* **Effect:** By invoking the dimensional rift within the designated frame, the caster and their vessel are instantaneously translated between two fixed points in the Aetherial Plane, irrespective of intervening distance.  
* **Implementation:** An event is triggered upon user collision or interaction with the designated Sigil (the "Door"), executing a simple translation command to the target location.

**UdonSharp Code: TeleportationDoor.cs**

```c#
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class TeleportationDoor : UdonSharpBehaviour
{
    // The target location and rotation for the player destination
    [Tooltip("The Transform representing the destination point.")]
    public Transform TargetLocation;

    public override void Interact()
    {
        // Only the local player can be teleported
        VRCPlayerApi localPlayer = Networking.LocalPlayer;
        if (localPlayer != null)
        {
            localPlayer.TeleportTo(TargetLocation.position, TargetLocation.rotation);
        }
    }
}
```

### II. The Whorl of Perpetual Motion (ObjectSpinner.cs)

* **Effect:** This continuous motion enchantment imbues a chosen artifact with endless rotational energy, allowing for configurable spin along all three axes. Useful for mystical displays and rotating platforms for the initiated.  
* **Implementation:** Uses a VRC.Udon.Common.Interfaces.IUdonEventReceiver to constantly update the object's rotation based on adjustable axes and speed.

**UdonSharp Code: ObjectSpinner.cs**

```c#
using UdonSharp;
using UnityEngine;

public class ObjectSpinner : UdonSharpBehaviour
{
    [Tooltip("Target Transform to rotate. If left empty, this object will rotate.")]
    public Transform TargetObject;
    
    [Tooltip("Rotation speed in degrees per second for X, Y, and Z axes.")]
    public Vector3 RotationAngles = new Vector3(0, 45, 0);

    private Transform currentTarget;

    private void Start()
    {
        // Use this object if no target is specified
        currentTarget = TargetObject == null ? transform : TargetObject;
    }

    // Runs every frame for continuous motion
    public void Update()
    {
        if (currentTarget != null)
        {
            // Rotate by the defined angles scaled by Time.deltaTime
            currentTarget.Rotate(RotationAngles * Time.deltaTime);
        }
    }
}
```

### III. The Conjuration of Distant Destruction (SummonGun.cs & DestructiveProjectile.cs)

* **Effect:** By drawing power from the Aether, this high-level Invocation materializes a projectile-firing implement directly into the supplicant's hand. Its projectiles are specially enchanted to enact the Destructible Block Enchantment upon impact, and also impart kinetic force onto free-moving physical objects, adhering to the Laws of World Physics.  
* **Requirements Met:**  
  * **Arcane Conjuration:** Instantly provides the player with an interactive artifact.  
  * **The Destructibility Rune:** The projectile is configured to seek the **DestructibleObject** property on impact, triggering the block's **shattering script**.  
  * **The Laws of World Physics:** Striking blocks must impart force, enabling interaction with **pushable/pullable blocks and orbs**.

**UdonSharp Code: SummonGun.cs**

```c#
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class SummonGun : UdonSharpBehaviour
{
    public GameObject GunPrefab;
    [Tooltip("A child object of the player's avatar root (e.g., a hand bone) for attachment.")]
    public Transform HandTarget; 
    private GameObject spawnedGun;

    public override void Interact()
    {
        VRCPlayerApi localPlayer = Networking.LocalPlayer;

        if (localPlayer != null && spawnedGun == null)
        {
            // Instantiate and set ownership for networking
            spawnedGun = VRC.SDKBase.VRCInstantiate(GunPrefab);
            Networking.SetOwner(localPlayer, spawnedGun);
            
            // Attach to the player's hand
            spawnedGun.transform.SetParent(HandTarget, false);
            spawnedGun.transform.localPosition = Vector3.zero;
            spawnedGun.transform.localRotation = Quaternion.identity;
        }
    }
}
```

**UdonSharp Code: DestructiveProjectile.cs**

```c#
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class DestructiveProjectile : UdonSharpBehaviour
{
    public float ExplosionForce = 500f;
    public float ExplosionRadius = 5f;
    
    // Physics and Destructibility check on collision
    public void OnCollisionEnter(Collision other)
    {
        // Object Destructibility: Check for the DestructibleBlock component
        DestructibleBlock destructible = other.gameObject.GetComponent<DestructibleBlock>();

        if (destructible != null)
        {
            destructible.TriggerDestruction();
        }

        // World Physics: Impart force to any object with a Rigidbody
        if (other.rigidbody != null)
        {
            other.rigidbody.AddExplosionForce(ExplosionForce, transform.position, ExplosionRadius);
        }

        // Destroy the projectile object itself
        Destroy(gameObject);
    }
}
```

### IV. The Invocation of the Haptic Edge (SummonSword.cs & HapticSwordBlade.cs)

* **Effect:** A focused Incantation that conjures a blade of pure energy into the hand of the faithful. The blade is keyed to resonate with the wearer's tactile senses, generating a pulse of **Haptic Feedback** upon striking a physical object. This strike also fulfills the conditions to trigger the ***Destructible Block Enchantment***.  
* **Requirements Met:**  
  * **Arcane Conjuration:** Instantly provides the player with a potent artifact.  
  * **The Haptic Resonance:** The script integrates with the controller's senses, generating a **vibration pulse** upon collision detection.  
  * **The Destructibility Rune:** The slash/collision event must trigger the **shattering sequence** of destructible objects.

**UdonSharp Code: SummonSword.cs**

```c#
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class SummonSword : UdonSharpBehaviour
{
    public GameObject SwordPrefab;
    [Tooltip("A child object of the player's avatar root (e.g., a hand bone) for attachment.")]
    public Transform HandTarget;
    private GameObject spawnedSword;

    public override void Interact()
    {
        VRCPlayerApi localPlayer = Networking.LocalPlayer;

        if (localPlayer != null && spawnedSword == null)
        {
            // Instantiate and set ownership for networking
            spawnedSword = VRC.SDKBase.VRCInstantiate(SwordPrefab);
            Networking.SetOwner(localPlayer, spawnedSword);
            
            // Attach to the player's hand
            spawnedSword.transform.SetParent(HandTarget, false);
            spawnedSword.transform.localPosition = Vector3.zero;
            spawnedSword.transform.localRotation = Quaternion.identity;
        }
    }
}
```

**UdonSharp Code: HapticSwordBlade.cs**

```c#
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class HapticSwordBlade : UdonSharpBehaviour
{
    public float HapticStrength = 0.5f; // Intensity of the vibration
    public float HapticDuration = 0.1f;  // Length of the vibration pulse
    
    public void OnCollisionEnter(Collision other)
    {
        VRCPlayerApi localPlayer = Networking.LocalPlayer;
        
        // 1. Haptic Feedback: Check if the local player owns the sword (i.e., is holding it)
        if (localPlayer != null && Networking.IsOwner(localPlayer, transform.root.gameObject))
        {
            // Trigger a short haptic pulse on the right controller (assuming right-hand hold)
            localPlayer.PlayHapticEventInHand(VRC_SDKBase.VRC_PlayerApi.HandType.RIGHT, HapticStrength, HapticDuration, 0.05f);
        }

        // 2. Object Destructibility: Check for DestructibleBlock component
        DestructibleBlock destructible = other.gameObject.GetComponent<DestructibleBlock>();
        if (destructible != null)
        {
            destructible.TriggerDestruction();
        }
    }
}
```

