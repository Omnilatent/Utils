# Debug Menu — Spec

A reusable in-game debug menu for Omnilatent Utils, based on the Fit-In-Case debugger
(`DebugController`, `DebuggerButtonPages`) but with no game-specific code.

## Goals

1. A persistent debug button that opens the debug menu with a tap or a double tap (configurable).
   Default look: a transparent red square, top-left. The button can be dragged to a new spot,
   and the spot is remembered.
2. The menu is a window built from a prefab template. A project can restyle it by assigning a
   prefab variant of the window and/or of each item template.
3. A project adds items **from code** or **in the window prefab**. Item kinds:
   - Button — one action.
   - Toggle — a bool with a getter and setter.
   - Input — a text field plus an action button (wider than a button), e.g. "Load level [ 12 ] Go".
   - Label — read-only text, refreshed while visible (FPS, scene name, segment...).
4. Items are grouped into **tabs** (pages). Each tab is one scrolling list.

Out of scope: a console or log viewer, search, persisting toggle values (the project's setter owns that).

## Module config: `OmniDebugConfig`

One ScriptableObject for the whole DebugTools module (not only the menu):
`Resources/OmniDebugConfig`, created through *Create > Omnilatent > Debug Config*. The package does not ship this asset,
and every field has a default that applies when it is missing. `OmniDebugConfig.Instance` loads it lazily,
and when the asset is missing it falls back to an in-memory instance holding the defaults.

General section (sets initial values; the existing static fields stay writable at runtime):

| Field | Default | Applies to |
|---|---|---|
| `debugModeOnStart` | false | `DebugManager.DebugModeActive` at startup |
| `showErrorMessageInRelease` | false | `DebugManager.showErrorMessageInRelease` |

`debugMenu` section (`DebugMenuSettings`, serializable class), described below. Future DebugTools features
add their own section here instead of a new asset.

## Spawning

- `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]` applies the General section, then spawns the menu once and calls `DontDestroyOnLoad` on it.

| `debugMenu` field | Default | Meaning |
|---|---|---|
| `autoSpawn` | true | false = the project places the menu prefab itself |
| `menuPrefab` | null → `Resources/OmniDebugMenu` | a variant to spawn instead |
| `visibility` | `DebugModeFlag.DevBuild` | the menu shows when `DebugManager.CheckDebugFlag(visibility)` is true; re-checked on `DebugManager.onDebugModeChange` |
| `triggerMode` | `Tap` | `Tap` or `DoubleTap` |
| `doubleTapWindow` | 0.3 s | max gap between the two taps |
| `rememberButtonPosition` | true | stores the dragged position in PlayerPrefs |

- If a scene already holds a `DebugMenu`, auto-spawn is skipped, so placing the menu by hand still works.
- The menu runs on unscaled time, so it works while `timeScale == 0`.
- The scene needs an `EventSystem` (as for any uGUI).

## Code API (static, `Omnilatent.Utils.DebugMenu`)

```csharp
DebugMenuHandle AddButton(string label, Action onClick, string tab = "General");
DebugMenuHandle AddToggle(string label, Func<bool> get, Action<bool> set, string tab = "General");
DebugMenuHandle AddInput(string label, string buttonText, Action<string> onSubmit, string tab = "General", string defaultText = "");
DebugMenuHandle AddLabel(Func<string> text, string tab = "General");
void Open(); void Close(); void Toggle(); bool IsOpen { get; }
```

- Registrations go into a static list, so they are valid before the menu spawns and survive scene loads.
- `DebugMenuHandle.Remove()` removes the item, for items owned by a scene object (call it in `OnDestroy`).
- Items in the same tab show in registration order. Tabs show in the order they first appear:
  tabs authored in the prefab first, then tabs from code.

## Project assets

`Editor/DebugMenuProjectSetup.cs`, using `Assets/Omnilatent/Extra/Resources` (where other Omnilatent modules keep project assets):
- Automatic (`[InitializeOnLoad]`, skipped in batch mode): when the project has no `OmniDebugConfig`, creates
  `Extra/Resources/OmniDebugConfig.asset`. Nothing else is created automatically.
- *Tools/Omnilatent/Debug Menu/Create Prefab Variants*: creates `Extra/Resources/DebugMenu/DebugMenuWindow Variant.prefab` and
  `OmniDebugMenu Variant.prefab` (whichever are missing). The menu variant's `windowPrefab` points at the window variant, and the
  config's `menuPrefab` is set to the menu variant when it is empty.

The menu does not nest the window: `DebugMenu.windowPrefab` is created under the canvas in `Awake`, because a prefab variant
cannot swap a nested prefab of its base.

## Prefab authoring

- `DebugMenuWindow` has a tab bar, a pages root and the item templates.
- An authored tab is a child of the pages root with a `DebugMenuPage` component (`title`). A code item whose `tab`
  matches that title goes into that page, after the authored items.
- An authored item is an instance of an item prefab placed in a page's content. Wire its event in the Inspector:
  `Button.onClick`, `Toggle.onValueChanged`, or `DebugInputItem.onSubmit` (string).

## Assets (all under `DebugTools/DebugMenu/`)

| File | Role |
|---|---|
| `DebugMenu.cs` | static API + registry; root component (visibility, spawning) |
| `../OmniDebugConfig.cs` | module ScriptableObject (General + `DebugMenuSettings`), in `DebugTools/` |
| `DebugMenuTrigger.cs` | tap / double tap / drag on the button |
| `DebugMenuWindow.cs`, `DebugMenuPage.cs` | tabs, pages, building code items from templates |
| `DebugMenuSettings.cs` | the `debugMenu` section of `OmniDebugConfig` |
| `Items/DebugButtonItem`, `DebugToggleItem`, `DebugInputItem`, `DebugLabelItem` | item components |
| `Resources/OmniDebugMenu.prefab` | default menu (Canvas, trigger, nested window) |
| `Prefabs/DebugMenuWindow.prefab`, `Prefabs/Items/*.prefab` | default window and item templates |

## Testing

Game UI, so no unit tests (project policy). Verification = compile check in Warlord + manual checklist on device/editor.
