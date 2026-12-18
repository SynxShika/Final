using UnityEditor;
using UnityEngine;

namespace MGI.Medal.Editor
{
    /// <summary>
    /// Adds the Medal page to Project Settings and creates the settings asset the first time the page is opened.
    /// </summary>
    static class MedalSettingsProvider
    {
        // Outside the package folder, so package updates never overwrite it
        const string Folder = "Assets/Resources";
        const string AssetPath = Folder + "/" + MedalSettings.ResourceName + ".asset";
        const string PortalUrl = "https://medal.tv/portal";

        [SettingsProvider]
        static SettingsProvider Create()
        {
            SerializedObject settings = null;

            return new SettingsProvider("Project/Medal", SettingsScope.Project)
            {
                keywords = new[] { "Medal", "Public Key", "Clip", "Screenshot" },
                activateHandler = (_, _) => settings = new SerializedObject(LoadOrCreate()),
                guiHandler = _ =>
                {
                    settings.Update();

                    EditorGUILayout.HelpBox(
                        "Get your public key from the Medal Developer Portal. It identifies your game to Medal, is not a secret, and is included in your build.\n" +
                        "Saved in " + AssetPath + ".",
                        MessageType.None);

                    EditorGUILayout.PropertyField(settings.FindProperty("publicKey"), new GUIContent("Public Key"));
                    settings.ApplyModifiedProperties();

                    EditorGUILayout.Space();
                    if (GUILayout.Button("Open Medal Developer Portal"))
                        Application.OpenURL(PortalUrl);
                },
            };
        }

        static MedalSettings LoadOrCreate()
        {
            var settings = AssetDatabase.LoadAssetAtPath<MedalSettings>(AssetPath);
            if (settings != null)
                return settings;

            if (!AssetDatabase.IsValidFolder(Folder))
                AssetDatabase.CreateFolder("Assets", "Resources");

            settings = ScriptableObject.CreateInstance<MedalSettings>();
            AssetDatabase.CreateAsset(settings, AssetPath);
            AssetDatabase.SaveAssets();

            return settings;
        }
    }
}
