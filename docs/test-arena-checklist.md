# Test Arena Checklist

Use this checklist to validate the spell system in a dedicated scene before integrating into a production world.

## 1. Scene Setup

- Create scene: `TestArena`.
- Add floor collider and simple walls.
- Place 6 to 10 destructible blocks in front of the spawn point.
- Add 3 physics props (orbs or crates) with rigidbodies for force testing.
- Add one summon terminal for gun and one for sword.

## 2. Gun Summon Validation

- Interact with gun terminal once.
- Confirm one gun instance attaches to the expected hand target.
- Interact again and confirm duplicate gun is not spawned.
- Fire projectile into a destructible block.

Expected result:
- Block disables and optional breakup effect appears.
- Projectile is removed after impact.

## 3. Projectile Physics Validation

- Fire projectile near free physics props.
- Confirm `ExplosionForce` pushes nearby props.
- Vary `ExplosionRadius` and verify behavior changes as expected.

Expected result:
- Props move consistently with configured force values.

## 4. Sword Summon Validation

- Interact with sword terminal once.
- Confirm one sword instance attaches to the configured hand target.
- Interact again and confirm duplicate sword is not spawned.

## 5. Sword Collision and Haptics

- Strike a destructible block with the sword blade collider.
- Confirm local haptic pulse is felt by the owner.
- Confirm block destruction trigger fires.

Expected result:
- Haptics occur only for owner-held sword interactions.
- Destructible targets respond to blade impact.

## 6. Multiplayer Spot Checks

- Test with two clients.
- Client A summons gun and sword.
- Client B observes object ownership and interaction outcomes.

Expected result:
- Ownership is assigned to summoning client.
- Interaction behavior remains consistent across both clients.

## 7. Regression Checks

- No null reference errors when optional fields are unassigned.
- No runaway spawning loops.
- No collision spam causing repeated destruction on inactive targets.

## 8. Sign-Off Criteria

Mark the arena pass as complete only when all are true:

- Summon gun flow passes
- Projectile destruction flow passes
- Projectile force flow passes
- Summon sword flow passes
- Sword haptic flow passes
- Multiplayer ownership checks pass
