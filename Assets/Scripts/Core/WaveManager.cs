using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [SerializeField] private FormationController formation;
    [SerializeField] private Projectile playerBulletPrefab;
    [SerializeField] private Projectile alienBulletPrefab;
    [SerializeField] private float baseSpeed = 1.5f;
    [SerializeField] private float speedPerWave = 0.3f;
    [SerializeField] private float baseFireInterval = 1.5f;
    [SerializeField] private float fireIntervalStep = 0.12f;
    [SerializeField] private float minFireInterval = 0.4f;
    [SerializeField] private float nextWaveDelay = 1.5f;

    private int remaining;

    public int Wave { get; private set; } = 1;
    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }
    public ObjectPool<Projectile> PlayerBullets { get; private set; }
    public ObjectPool<Projectile> AlienBullets { get; private set; }

    public float SpeedForWave(int wave) { return baseSpeed + (wave - 1) * speedPerWave; }
    public float FireIntervalForWave(int wave) { return Mathf.Max(minFireInterval, baseFireInterval - (wave - 1) * fireIntervalStep); }
    public float FormationSpeed { get { return SpeedForWave(Wave); } }
    public float FireInterval { get { return FireIntervalForWave(Wave); } }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        PlayerBullets = new ObjectPool<Projectile>(playerBulletPrefab, transform, 5);
        AlienBullets = new ObjectPool<Projectile>(alienBulletPrefab, transform, 10);
    }

    private void OnEnable()
    {
        GameEvents.AlienDestroyed += OnAlienDestroyed;
        GameEvents.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        GameEvents.AlienDestroyed -= OnAlienDestroyed;
        GameEvents.GameOver -= OnGameOver;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        BeginWave();
    }

    private void Update()
    {
        if (IsGameOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void BeginWave()
    {
        remaining = formation.Spawn();
        GameEvents.RaiseWaveStarted(Wave);
    }

    private void OnAlienDestroyed(Alien alien)
    {
        Score += alien.Points;
        remaining--;
        if (remaining <= 0 && !IsGameOver)
        {
            GameEvents.RaiseWaveCleared();
            StartCoroutine(NextWave());
        }
    }

    private IEnumerator NextWave()
    {
        yield return new WaitForSeconds(nextWaveDelay);
        if (IsGameOver) yield break;
        Wave++;
        BeginWave();
    }

    private void OnGameOver()
    {
        IsGameOver = true;
    }
}
