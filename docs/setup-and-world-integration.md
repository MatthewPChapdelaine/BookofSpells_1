# Setup and World Integration

This guide wires the spell scripts into a VRChat world project.

Companion references:

- `docs/prefab-wiring-templates.md` for concrete prefab hierarchy and component wiring.
- `docs/test-arena-checklist.md` for end-to-end validation in a dedicated test scene.

## 1. Import Requirements

- Import VRChat SDK3 Worlds.
- Import UdonSharp.
- Import this repo as a Unity package using:
	- `https://github.com/<your-account>/BookofSpells_1.git?path=/Packages/com.bookofspells.udonspells`

Fallback:

- Copy `Assets/UdonSpells/Scripts` into your world project if you are not using Package Manager.

## 2. Create Core Destructible Target

1. Create a block GameObject with a collider.
2. Add `DestructibleBlock`.
3. Optionally assign `FallApartPrefab` for visual fragments.
4. If using physics, add a `Rigidbody` and tune mass/drag.

## 3. Configure Summon Gun

1. Create a world interactable object and add `SummonGun`.
2. Assign `GunPrefab`.
3. Assign `HandTarget` to the intended avatar hand attachment transform.
4. Ensure projectile prefab uses `DestructiveProjectile` and has a collider.

## 4. Configure Summon Sword

1. Create an interactable object and add `SummonSword`.
2. Assign `SwordPrefab`.
3. Assign `HandTarget`.
4. Add `HapticSwordBlade` to the sword blade collider object.

## 5. Networking and Ownership

- Summon scripts call `Networking.SetOwner` on spawned weapons.
- Keep authoritative interactions tied to owner checks where relevant.
- If destruction visuals should be network-visible, use networked spawning patterns for breakup prefabs.

## 6. Physics Tuning

- Start projectile `ExplosionForce` around `300-700`.
- Use `ExplosionRadius` around `2-6` for tight arena interactions.
- Tune rigidbody mass on props to produce stable push/pull behavior.

## 7. Validation Checklist

- Summoning only creates one held instance per player.
- Projectiles destroy destructible targets and push rigidbody objects.
- Sword collisions trigger haptics for owner and destroy destructibles.
- No null references on unassigned optional fields during play tests.
