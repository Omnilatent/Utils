using UnityEngine;

namespace Omnilatent.Utils
{
    /// <summary>
    /// Settings for the whole DebugTools module. Create one at Resources/OmniDebugConfig (Create > Omnilatent > Debug Config);
    /// without it every setting keeps its default.
    /// </summary>
    [CreateAssetMenu(fileName = ResourcePath, menuName = "Omnilatent/Debug Config")]
    public class OmniDebugConfig : ScriptableObject
    {
        public const string ResourcePath = "OmniDebugConfig";

        [Header("General")]
        [Tooltip("Initial value of DebugManager.DebugModeActive.")]
        public bool debugModeOnStart;

        [Tooltip("Initial value of DebugManager.showErrorMessageInRelease.")]
        public bool showErrorMessageInRelease;

        [Header("Debug Menu")]
        public DebugMenuSettings debugMenu = new DebugMenuSettings();

        static OmniDebugConfig instance;

        public static OmniDebugConfig Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<OmniDebugConfig>(ResourcePath);
                    if (instance == null) instance = CreateInstance<OmniDebugConfig>();
                }
                return instance;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void ApplyGeneral()
        {
            instance = null; // reload when domain reload is off
            DebugManager.DebugModeActive = Instance.debugModeOnStart;
            DebugManager.showErrorMessageInRelease = Instance.showErrorMessageInRelease;
        }
    }
}
