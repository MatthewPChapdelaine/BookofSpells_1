# Arcane Compendium: Spell Catalog

This catalog formalizes each Udon script as a reusable spell.

## Existing Spells (Referenced)

These are intentionally not implemented in this repository because they already exist in your personal toolset.

- The Sigil of Immediate Passage (Teleportation Door)
- The Whorl of Perpetual Motion (Object Spinner)

## Implemented in This Repository

- `DestructibleBlock.cs`
  - Core component used by weapon interactions.
  - Spawns optional breakup effect and disables the original target.

- `SummonGun.cs`
  - Spawns a gun prefab and attaches it to a configured hand target.
  - Assigns ownership to the local player for multiplayer-safe interaction.

- `DestructiveProjectile.cs`
  - On collision, triggers `DestructibleBlock` if present.
  - Applies explosion force to rigidbody targets.

- `SummonSword.cs`
  - Spawns a sword prefab and attaches it to a configured hand target.
  - Assigns ownership to the local player.

- `HapticSwordBlade.cs`
  - On collision, checks ownership and plays local haptic feedback.
  - Triggers `DestructibleBlock` when applicable.

## Dependencies

- Unity 2022 LTS (VRChat-compatible)
- VRChat SDK3 Worlds
- UdonSharp

## Design Notes

- This repo is a source-level grimoire, not a complete scene package.
- Prefabs and world-specific wiring are documented in setup instructions.
