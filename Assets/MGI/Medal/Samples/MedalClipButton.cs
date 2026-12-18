using UnityEngine;

namespace MGI.Medal.Samples
{
    /// <summary>
    /// Shows an on-screen button that asks Medal to save a clip.
    /// Set your public key in Project Settings → Medal, fill in the event from the Medal Developer Portal, then press Play with Medal running.
    /// </summary>
    public class MedalClipButton : MonoBehaviour
    {
        [SerializeField] uint eventId = 1;
        [SerializeField] string eventName = "Sample clip";

        string status = "Ready";
        GUIStyle buttonStyle;
        GUIStyle labelStyle;

        async void SaveClip()
        {
            status = "Saving...";
            MedalResult result = await new MedalClient().SaveClip(eventId, eventName);
            status = result.ClipScheduled ? "Clip scheduled" : $"No clip: {result.ErrorCode}";
        }

        void OnGUI()
        {
            buttonStyle ??= new GUIStyle(GUI.skin.button) { fontSize = 32 };
            labelStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.MiddleCenter };

            const float width = 400, height = 120, labelHeight = 40;
            GUILayout.BeginArea(new Rect((Screen.width - width) / 2, (Screen.height - height - labelHeight) / 2, width, height + labelHeight));
            if (GUILayout.Button("Save Medal clip", buttonStyle, GUILayout.Height(height))) SaveClip();
            GUILayout.Label(status, labelStyle, GUILayout.Height(labelHeight));
            GUILayout.EndArea();
        }
    }
}
