# Debug Menu — Plan

Spec: `DebugMenu-spec.md`. Work runs inline in the Warlord project (Utils is a submodule at `Assets/Omnilatent/Utils`).

1. **Scripts**: `DebugTools/OmniDebugConfig.cs` (module config, applied to `DebugManager` at startup), then in
   `DebugTools/DebugMenu/`: `DebugMenu` (registry, API, root), `DebugMenuTrigger`,
   `DebugMenuWindow`, `DebugMenuPage`, the item base class and the 4 item kinds. All live in the existing `Omnilatent.Utils` asmdef
   (it already references TextMeshPro).
2. **Compile check**: refresh Unity through MCP, then read the console until it has no errors.
3. **Prefabs**: build them with a one-off editor script run through Unity MCP `execute_code`:
   item templates → window (tab button template, page template, one tab named "General") → `Resources/OmniDebugMenu`
   (Canvas overlay sort 32000, CanvasScaler 1080x1920 match 0.5, trigger 120x120 red at alpha 0.35 top-left, window inactive).
4. **Smoke test in Play Mode**: a temporary script registers one item of each kind in two tabs. Open the menu with tap,
   double tap and drag, then check through MCP and a screenshot. Remove the script afterwards.
5. **Docs**: a README section (Vietnamese, like the rest of the file) + a CHANGELOG entry + bump package.json to 1.1.0.
6. **Manual checklist** for the user.
