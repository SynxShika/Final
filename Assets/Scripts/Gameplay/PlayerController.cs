using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float limitX = 10f;
    [SerializeField] private float fireCooldown = 0.4f;
    [SerializeField] private float destroyedTime = 1f;
    [SerializeField] private float respawnTime = 1.5f;
    [SerializeField] private int startLives = 3;

    private abstract class PlayerState
    {
        protected readonly PlayerController Owner;
        protected float Timer;

        protected PlayerState(PlayerController owner) { Owner = owner; }

        public virtual void Enter() { Timer = 0f; }
        public virtual void Tick() { Timer += Time.deltaTime; }
        public virtual void Hit() { }
    }

    private class ActiveState : PlayerState
    {
        public ActiveState(PlayerController owner) : base(owner) { }

        public override void Enter()
        {
            base.Enter();
            Owner.SetVisible(true);
            Owner.SetCollidable(true);
        }

        public override void Tick()
        {
            Owner.Move();
            Owner.TryFire();
        }

        public override void Hit()
        {
            Owner.LoseLife();
        }
    }

    private class DestroyedState : PlayerState
    {
        public DestroyedState(PlayerController owner) : base(owner) { }

        public override void Enter()
        {
            base.Enter();
            Owner.SetVisible(false);
            Owner.SetCollidable(false);
        }

        public override void Tick()
        {
            base.Tick();
            if (Owner.Lives > 0 && Timer >= Owner.destroyedTime) Owner.ChangeState(Owner.respawning);
        }
    }

    private class RespawningState : PlayerState
    {
        public RespawningState(PlayerController owner) : base(owner) { }

        public override void Enter()
        {
            base.Enter();
            Owner.transform.position = new Vector3(0f, Owner.transform.position.y, 0f);
            Owner.SetCollidable(false);
        }

        public override void Tick()
        {
            base.Tick();
            Owner.Move();
            Owner.SetVisible(Mathf.FloorToInt(Timer * 10f) % 2 == 0);
            if (Timer >= Owner.respawnTime) Owner.ChangeState(Owner.active);
        }
    }

    private PlayerState current;
    private PlayerState active;
    private PlayerState destroyed;
    private PlayerState respawning;
    private SpriteRenderer cachedRenderer;
    private Collider2D cachedCollider;
    private float fireTimer;

    public int Lives { get; private set; }

    private void Awake()
    {
        cachedRenderer = GetComponent<SpriteRenderer>();
        cachedCollider = GetComponent<Collider2D>();
        active = new ActiveState(this);
        destroyed = new DestroyedState(this);
        respawning = new RespawningState(this);
    }

    private void Start()
    {
        Lives = startLives;
        GameEvents.RaiseLivesChanged(Lives);
        ChangeState(active);
    }

    private void Update()
    {
        if (WaveManager.Instance.IsGameOver) return;
        fireTimer -= Time.deltaTime;
        current.Tick();
    }

    private void ChangeState(PlayerState next)
    {
        current = next;
        current.Enter();
    }

    public void Hit()
    {
        current.Hit();
    }

    private void LoseLife()
    {
        Lives--;
        GameEvents.RaiseLivesChanged(Lives);
        ChangeState(destroyed);
        if (Lives <= 0) GameEvents.RaiseGameOver();
    }

    private void SetVisible(bool value)
    {
        cachedRenderer.enabled = value;
    }

    private void SetCollidable(bool value)
    {
        cachedCollider.enabled = value;
    }

    private void Move()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;
        float axis = 0f;
        if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) axis -= 1f;
        if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) axis += 1f;
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + axis * moveSpeed * Time.deltaTime, -limitX, limitX);
        transform.position = pos;
    }

    private void TryFire()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null || fireTimer > 0f || !kb.spaceKey.isPressed) return;
        fireTimer = fireCooldown;
        Projectile bullet = WaveManager.Instance.PlayerBullets.Get(transform.position + Vector3.up * 0.8f);
        bullet.Launch(Vector3.up, true, WaveManager.Instance.PlayerBullets);
    }
}
