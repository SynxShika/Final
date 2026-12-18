using System.Collections.Generic;
using UnityEngine;

public class FormationController : MonoBehaviour
{
    [SerializeField] private Alien alienPrefab;
    [SerializeField] private int rows = 5;
    [SerializeField] private int columns = 11;
    [SerializeField] private float spacing = 1.2f;
    [SerializeField] private float startY = 5f;
    [SerializeField] private float sideLimit = 10f;
    [SerializeField] private float dropDistance = 0.6f;
    [SerializeField] private float loseY = -5f;
    [SerializeField] private float speedUpFactor = 2.5f;

    private readonly List<Alien> aliens = new List<Alien>();
    private int alive;
    private int direction = 1;
    private bool active;
    private bool edgesDirty;
    private float minX;
    private float maxX;
    private float minY;
    private float fireTimer;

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

    public int Spawn()
    {
        if (aliens.Count == 0)
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    aliens.Add(AlienFactory.Create(alienPrefab, transform, r));
                }
            }
        }

        transform.position = new Vector3(0f, startY, 0f);
        float startX = -(columns - 1) * spacing * 0.5f;
        int index = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Alien alien = aliens[index++];
                alien.transform.localPosition = new Vector3(startX + c * spacing, -r * spacing, 0f);
                alien.gameObject.SetActive(true);
            }
        }

        alive = aliens.Count;
        direction = 1;
        edgesDirty = true;
        active = true;
        fireTimer = WaveManager.Instance.FireInterval;
        return alive;
    }

    private void OnAlienDestroyed(Alien alien)
    {
        alive--;
        edgesDirty = true;
    }

    private void OnGameOver()
    {
        active = false;
    }

    private void RecalculateEdges()
    {
        minX = float.MaxValue;
        maxX = float.MinValue;
        minY = float.MaxValue;
        for (int i = 0; i < aliens.Count; i++)
        {
            if (!aliens[i].gameObject.activeSelf) continue;
            Vector3 p = aliens[i].transform.localPosition;
            if (p.x < minX) minX = p.x;
            if (p.x > maxX) maxX = p.x;
            if (p.y < minY) minY = p.y;
        }
        edgesDirty = false;
    }

    private void Update()
    {
        if (!active || alive <= 0) return;

        if (edgesDirty) RecalculateEdges();

        float cleared = 1f - alive / (float)aliens.Count;
        float speed = WaveManager.Instance.FormationSpeed * (1f + speedUpFactor * cleared);
        Vector3 pos = transform.position;
        pos.x += direction * speed * Time.deltaTime;

        if (direction > 0 && pos.x + maxX > sideLimit)
        {
            pos.x = sideLimit - maxX;
            direction = -1;
            pos.y -= dropDistance;
        }
        else if (direction < 0 && pos.x + minX < -sideLimit)
        {
            pos.x = -sideLimit - minX;
            direction = 1;
            pos.y -= dropDistance;
        }
        transform.position = pos;

        if (pos.y + minY < loseY)
        {
            active = false;
            GameEvents.RaiseGameOver();
            return;
        }

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            fireTimer = WaveManager.Instance.FireInterval;
            Fire();
        }
    }

    private void Fire()
    {
        for (int tries = 0; tries < 20; tries++)
        {
            Alien shooter = aliens[Random.Range(0, aliens.Count)];
            if (!shooter.gameObject.activeSelf) continue;
            Projectile bullet = WaveManager.Instance.AlienBullets.Get(shooter.transform.position);
            bullet.Launch(Vector3.down, false, WaveManager.Instance.AlienBullets);
            return;
        }
    }
}
