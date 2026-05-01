# Book of Spells 1

Reusable UdonSharp "spell" library for VRChat worlds. This repository implements and documents a baseline set of spells from the instructional tome, with clear extension points for new worlds.

## Implemented Scope

- Existing spells (already owned separately; not reimplemented here)
	- Teleportation Door
	- Object Spinner
- New summon spells and support systems implemented in this repo
	- Summon Gun
	- Summon Sword
- Combat and interaction systems
	- Projectile force application
	- Destructible blocks
	- Sword haptics
	- Basic networking ownership flow for spawned objects

## Repository Layout

```text
docs/
	spell-catalog.md
	setup-and-world-integration.md
	prefab-wiring-templates.md
	test-arena-checklist.md
Assets/
	UdonSpells/
		Scripts/
			Core/
			Summoning/
Packages/
	com.bookofspells.udonspells/
		package.json
		Runtime/
```

## Runtime Requirements

- Unity 2022 LTS (VRChat supported version)
- VRChat SDK3 (Worlds)
- UdonSharp

## Import Into Any Unity Project

Preferred: Unity Package Manager from Git URL.

1. Push this repository to GitHub.
2. In Unity, open Package Manager.
3. Choose Add package from git URL.
4. Use:

`https://github.com/<your-account>/BookofSpells_1.git?path=/Packages/com.bookofspells.udonspells`

This installs the package-contained scripts directly into any compatible Unity project.

## Notes

- Scripts in this repository are source-level building blocks.
- Prefabs, animation controllers, and scene wiring are intentionally left to your world implementation and are documented in `docs/setup-and-world-integration.md` and `docs/prefab-wiring-templates.md`.
- Arena validation flow is documented in `docs/test-arena-checklist.md`.
