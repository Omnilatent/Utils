## 1.1.0
New features:
- DebugMenu: persistent debug button (tap / double tap, draggable) opening a tabbed debug window. Items (button, toggle,
  input + button, live label) can be added from code or placed in the window prefab.
- OmniDebugConfig: module-wide DebugTools settings asset (Resources/OmniDebugConfig).
- On import, creates Assets/Omnilatent/Extra/Resources/OmniDebugConfig.asset when the project has none.
- Tools/Omnilatent/Debug Menu/Create Prefab Variants: creates menu/window prefab variants in Extra/Resources/DebugMenu
  and assigns the menu variant in the config, so projects restyle there instead of in the package.

## 1.0.0
New features:
- PlatformCheckSwitchActive.
- Canvas Safe Area resizer.

Changes:
- Add Always flag to DebugModeFlag.

## 0.1.0

Initial version. Included:
- Error Logger.
- DebugManager.
- DebugSwitchActive.
- FPSCounter.
- ToastMessage.
- CommonFunctions.