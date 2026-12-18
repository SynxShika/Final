using System;

public static class GameEvents
{
    public static event Action<Alien> AlienDestroyed;
    public static event Action<int> LivesChanged;
    public static event Action<int> WaveStarted;
    public static event Action WaveCleared;
    public static event Action GameOver;

    public static void RaiseAlienDestroyed(Alien alien) { AlienDestroyed?.Invoke(alien); }
    public static void RaiseLivesChanged(int lives) { LivesChanged?.Invoke(lives); }
    public static void RaiseWaveStarted(int wave) { WaveStarted?.Invoke(wave); }
    public static void RaiseWaveCleared() { WaveCleared?.Invoke(); }
    public static void RaiseGameOver() { GameOver?.Invoke(); }
}
