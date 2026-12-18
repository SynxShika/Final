using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 14f;
    [SerializeField] private float limitY = 9f;

    private Vector3 direction;
    private bool fromPlayer;
    private ObjectPool<Projectile> pool;

    public void Launch(Vector3 dir, bool player, ObjectPool<Projectile> owner)
    {
        direction = dir;
        fromPlayer = player;
        pool = owner;
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
        if (Mathf.Abs(transform.position.y) > limitY) pool.Release(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (fromPlayer)
        {
            Alien alien = other.GetComponent<Alien>();
            if (alien == null) return;
            alien.Kill();
            pool.Release(this);
        }
        else
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player == null) return;
            player.Hit();
            pool.Release(this);
        }
    }
}
