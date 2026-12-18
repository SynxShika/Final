# Final
Final Exam – INFR 3110U Game Engine Design & Implementation
Name: Dylan Quan, ID: 100982485

<img width="1839" height="1043" alt="image" src="https://github.com/user-attachments/assets/6d4fd2bb-d1aa-4356-a597-af0643bc7f87" />


Controls: A / D or Left/Right arrows to move, Space to shoot, R to restart after Game Over

- Singleton: WaveManager(wave number, difficulty, score, pools)
- Factory: AlienFactory(row decides type, points, colour, size)
- Observer: GameEvents(C# events). Score, HUD, formation and wave-clear logic subscribe to AlienDestroyed. Plain C# events are used because they are typed, fast and need no scene objects
- State: PlayerController(Active, Destroyed, Respawning)
- Dirty Flag: FormationController edge bounds are only recalculated after an alien dies; HUD only rebuilds its text when an event marks it dirty
- Object Pool: custom generic ObjectPool<T> for player and alien bullets (aliens are also created once and reused each wave). A custom pool was written instead of UnityEngine.Pool to allow unique behaviour such as safe double-release
- Plugin: for this I'm using the Official Medal Auto-Clipping Plug-In from asset store to clip the gameplay
- Sources: https://assetstore.unity.com/packages/tools/integration/official-medal-auto-clipping-plug-in-420948
