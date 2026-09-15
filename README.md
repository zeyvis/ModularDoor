# ModularDoor

A data-driven key & locked-door system for Unity. Adding a new locked door to your game takes about a minute and requires **zero code changes**: create a key asset, drag it onto the door, done.


## Why

Locked doors are one of those features that quietly rot. You start with one door, then you need a golden door, then a stone door, and suddenly you have four near-identical scripts, an enum you have to edit every time, and UI strings hardcoded inside gameplay logic.

ModularDoor solves this by moving key identity into `ScriptableObject` assets and keeping gameplay, presentation and UI in separate, decoupled pieces. New key types cost one asset file. No enums, no switch statements, no string comparisons.

## Features

- **Add a door in ~1 minute** — create a key asset, assign it in the Inspector, done
- **No magic strings or enums** — key identity is the asset reference itself
- **Decoupled UI** — doors never reference the UI; they raise an event and any listener can render it
- **Extensible interaction system** — anything implementing `IInteractable` works with the player out of the box
- **Per-door configuration** — interaction prompt text is set per door in the Inspector
- **Own assets** — all door/key models and code are original and free to use

## Requirements

- Unity **2022.3 LTS** (developed on 2022.3.61f1)
- TextMesh Pro (included via Package Manager)
- Built-in Render Pipeline

## Getting Started

1. Clone the repo and open the project in Unity 2022.3 LTS
2. Open `Assets/Scenes/SampleScene.unity`
3. Press Play

**Controls:** `WASD` to move, mouse to look, `E` to interact.

## Adding a New Door

### 1. Create the key type

Right-click in the Project window → **Create → Inventory → Key Type**. Name it after your key, e.g. `SilverKey`.

That's the entire key definition. `KeyTypeSO` carries no data by design — the asset reference *is* the identity, so no enum or string ever needs updating.

### 2. Set up the door

Duplicate an existing door in the scene (or use your own model with a collider) and configure the `Door` component:

| Field | What it does |
|---|---|
| `Player Inventory` | The shared `PlayerInventory` asset (`Assets/Items/Inventory/`) |
| `Required Key Type` | The key asset you just created |
| `Door Animation` | Reference to the `DoorAnimation` component on the door mesh |
| `Info Text` | Prompt shown when the player looks at the door, e.g. *"Press E to open the silver door"* |

### 3. Place a key in the world

Duplicate a key object and set its `Key` component:

| Field | What it does |
|---|---|
| `Key Type` | The same key asset |
| `Player Inventory` | The same inventory asset |
| `Info Text` | Prompt shown when the player looks at the key |

That's it. The door now opens only for that key, and the key is consumed on use.

### Tuning the animation

`DoorAnimation` exposes `Speed` and `Target Angle`. Negative angles swing the other way — useful for double doors.

## Architecture

```
PlayerInteraction ──raycast──► IInteractable ──► Door ──► DoorAnimation
                                    ▲              │
                                    │              ▼
                                   Key      PlayerInventory (SO)
                                    │              ▲
                                    └──────────────┘
                                    │
                           InteractionEvents (static events)
                                    │
                                    ▼
                                InfoPanel (UI)
```

**`IInteractable`** — `PlayerInteraction` casts a ray forward each frame and resolves only this interface. It has no knowledge of `Door` or `Key`. Any new interactable type works with the player without touching player code.

**`InteractionEvents`** — a static event hub. Gameplay objects raise `OnInteractionStarted(string)` / `OnInteractionEnded()`; `InfoPanel` subscribes in `OnEnable` and unsubscribes in `OnDisable`. Gameplay logic holds no reference to the UI layer, so the UI can be replaced entirely without touching a single gameplay script.

**`KeyTypeSO`** — an intentionally empty `ScriptableObject`. Two keys are the same key if and only if they point at the same asset. Extend it with an icon, display name or rarity if your project needs one.

**`PlayerInventory`** — a `ScriptableObject` inventory holding key/amount pairs. No singleton, no scene manager: doors and keys reference the same asset through the Inspector.

**`Door` / `DoorAnimation`** — lock validation is separate from presentation. `DoorAnimation` is a coroutine-driven `Quaternion.Lerp` rotation and can be swapped for an Animator or DOTween implementation without touching the lock logic.

### Project layout

```
Assets/Scripts/
├── Interface/
│   └── IInteractable.cs        Interaction contract
├── Player/
│   ├── PlayerController.cs     CharacterController movement + mouse look
│   └── PlayerInteraction.cs    Forward raycast, focus enter/exit, input
├── Environment/
│   ├── Door.cs                 Lock validation, key consumption
│   └── DoorAnimation.cs        Open/close rotation
├── Items/
│   └── Key.cs                  Pickup, adds key to inventory
├── Managers/
│   ├── InteractionEvents.cs    Static event hub
│   └── InfoPanel.cs            TMP prompt renderer
└── ScriptableObject/
    ├── KeyType.cs              KeyTypeSO definition
    └── PlayerInventory.cs      SO-based inventory
```

Included key assets: `GoldenKey`, `StoneKey`, `WoodenKey`. Meshes: `Door.fbx`, `DoorFrame.fbx`, `Key.fbx`.

## Notes & Limitations

- **Inventory persistence in the Editor.** `PlayerInventory` is a `ScriptableObject`, so keys collected during Play Mode remain in the asset after you stop. Clear it manually, call `ClearInventory()` on start, or hold a runtime copy if you need a clean slate every session.
- **Legacy Input Manager.** Interaction is bound to `KeyCode.E` via `Input.GetKeyDown`. Swap `HandleInteractionInput()` in `PlayerInteraction` for the new Input System if your project uses it.
- **No layer mask on the raycast.** `PlayerInteraction` raycasts against everything within range. Add a `LayerMask` if your scene has many colliders.
- **Keys are destroyed on pickup.** `Key.Interact()` calls `Destroy`. For larger projects, route this through an object pool instead.

## Contributing

Issues and pull requests are welcome. If you build something on top of this, I'd like to hear about it.

## License

Released under the MIT License. Use it in commercial or personal projects, no attribution required.
