using UnityEngine;

namespace MGI.Medal
{
    /// <summary>
    /// Project-wide Medal settings. Edit them in Project Settings → Medal.
    /// The generated asset lives at Assets/Resources/MedalSettings.asset
    /// </summary>
    public sealed class MedalSettings : ScriptableObject
    {
        public const string ResourceName = "MedalSettings";

        [Tooltip("Your game's public key from the Medal Developer Portal")]
        [SerializeField]
        string publicKey;

        public string PublicKey => publicKey;

        /// <summary>
        /// Loads the settings asset, or returns null if it has not been created yet
        /// </summary>
        public static MedalSettings Load() => Resources.Load<MedalSettings>(ResourceName);
    }
}
