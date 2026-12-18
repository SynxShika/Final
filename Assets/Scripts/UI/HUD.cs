using UnityEngine;

public class HUD : MonoBehaviour
{
    private string text = string.Empty;
    private string centerText = string.Empty;
    private bool dirty = true;
    private int lives;
    private GUIStyle style;
    private GUIStyle centerStyle;

    private void OnEnable()
    {
        GameEvents.AlienDestroyed += OnAlienDestroyed;
        GameEvents.LivesChanged += OnLivesChanged;
        GameEvents.WaveStarted += OnWaveStarted;
        GameEvents.WaveCleared += MarkDirty;
        GameEvents.GameOver += MarkDirty;
    }

    private void OnDisable()
    {
        GameEvents.AlienDestroyed -= OnAlienDestroyed;
        GameEvents.LivesChanged -= OnLivesChanged;
        GameEvents.WaveStarted -= OnWaveStarted;
        GameEvents.WaveCleared -= MarkDirty;
        GameEvents.GameOver -= MarkDirty;
    }

    private void OnAlienDestroyed(Alien alien) { dirty = true; }
    private void OnLivesChanged(int value) { lives = value; dirty = true; }
    private void OnWaveStarted(int wave) { dirty = true; }
    private void MarkDirty() { dirty = true; }

    private void Rebuild()
    {
        WaveManager wm = WaveManager.Instance;
        text = "SCORE " + wm.Score.ToString("0000") + "     WAVE " + wm.Wave + "     LIVES " + lives;
        centerText = wm.IsGameOver ? "GAME OVER\nPress R to restart" : string.Empty;
        dirty = false;
    }

    private void OnGUI()
    {
        if (WaveManager.Instance == null) return;
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold };
            style.normal.textColor = Color.green;
            centerStyle = new GUIStyle(style) { fontSize = 48, alignment = TextAnchor.MiddleCenter };
            centerStyle.normal.textColor = Color.red;
        }
        if (dirty) Rebuild();
        GUI.Label(new Rect(20f, 10f, Screen.width - 40f, 40f), text, style);
        if (centerText.Length > 0) GUI.Label(new Rect(0f, 0f, Screen.width, Screen.height), centerText, centerStyle);
    }
}
