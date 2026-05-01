# Prefab Wiring Templates

These templates provide a concrete baseline for wiring prefabs and scene objects to the spell scripts.

## 1. Destructible Block Prefab

### Suggested Hierarchy

```text
DestructibleBlock_Root
  Mesh
  Collider
```

### Required Components

- `Collider` on root (BoxCollider or MeshCollider)
- `DestructibleBlock` on root

### Optional Components

- `Rigidbody` on root for push/pull behavior
  - Use non-kinematic if you want physical motion
  - Tune mass and drag for stable interactions

### Inspector Wiring

- `DestructibleBlock.FallApartPrefab`: optional fractured visual prefab

## 2. Fall Apart Effect Prefab

### Suggested Hierarchy

```text
FallApartEffect_Root
  Fragment_01
  Fragment_02
  Fragment_03
  ...
```

### Required Components

- `Rigidbody` on each fragment
- `Collider` on each fragment

### Optional Components

- Auto-cleanup script to despawn fragments after N seconds
- Particle system for dust burst

## 3. Gun Prefab

### Suggested Hierarchy

```text
Gun_Root
  Model
  Muzzle
  FirePoint
```

### Required Components

- `VRC_Pickup` on root if you want manual pickup behavior
- Firing script of your choice on root
- Projectile spawn point transform (`FirePoint`)

### Projectile Prefab Requirements

- `Collider` (not trigger for collision callbacks)
- `Rigidbody`
- `DestructiveProjectile`

### Scene Object That Summons Gun

- Any interactable object with `SummonGun`

Inspector fields:
- `SummonGun.GunPrefab` -> gun prefab
- `SummonGun.HandTarget` -> hand anchor transform

## 4. Sword Prefab

### Suggested Hierarchy

```text
Sword_Root
  Handle
  Blade
```

### Required Components

- `Collider` on blade (non-trigger for collision callbacks)
- `Rigidbody` on root or blade (depending on your setup)
- `HapticSwordBlade` on blade object

### Optional Components

- `VRC_Pickup` on root for pickup workflow
- Trail renderer on blade for slash feedback

### Scene Object That Summons Sword

- Any interactable object with `SummonSword`

Inspector fields:
- `SummonSword.SwordPrefab` -> sword prefab
- `SummonSword.HandTarget` -> hand anchor transform

## 5. Hand Target Patterns

Choose one approach and keep it consistent in your world:

- Fixed world anchor per spawn station (simple, works for demos)
- Runtime hand binding helper (advanced, avatar-dependent)

For fast validation, use a fixed transform and focus on spell behavior first.

## 6. Collision Reliability Notes

- At least one colliding object must have a non-kinematic `Rigidbody`.
- Ensure colliders are not both set to trigger for `OnCollisionEnter` paths.
- Use layer collision matrix settings that allow weapon/target contact.
