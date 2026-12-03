using System;
using UnityEngine;

namespace Omnilatent.Utils
{
    [Serializable]
    public class DebugMenuSettings
    {
        public enum TriggerMode { Tap = 0, DoubleTap = 1 }

        [Tooltip("Spawn the menu at startup. Turn off to place the menu prefab in a scene yourself.")]
        public bool autoSpawn = true;

        [Tooltip("Menu to spawn, e.g. a restyled variant. Empty = Resources/OmniDebugMenu.")]
        public DebugMenu menuPrefab;

        [Tooltip("The debug button shows while DebugManager.CheckDebugFlag(visibility) is true.")]
        public DebugModeFlag visibility = DebugModeFlag.DevBuild;

        public TriggerMode triggerMode = TriggerMode.Tap;

        [Tooltip("Max seconds between the two taps of a double tap.")]
        [Min(0.05f)] public float doubleTapWindow = 0.3f;

        [Tooltip("Keep the spot the button was dragged to across sessions.")]
        public bool rememberButtonPosition = true;
    }
}
