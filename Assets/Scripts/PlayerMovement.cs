using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerMode { Cube, Ship }

public class PlayerMovement : MonoBehaviour
{
    public GameObject CubeVisualObject;
    public GameObject ShipVisualObject;

    public float Speed = 1.0f;
    public float JumpForce = 1.0f;
    public float RotationSpeed = 1.0f;
    public float FlySpeed = 8f;
    public float ShipGravityScale = 1.5f;

    public Transform GroundCheck;
    public Transform CubeVisual;
    public Transform ShipVisual;
    public ParticleSystem GroundParticles;
    public float TimeBetweenParticles = 0.1f;
    public ParticleSystem DeadParticles;
    public StressReceiver CameraStress;
    public AudioClip DeathSound, JumpSound;

    public Sprite CubeSprite;
    public Sprite ShipSprite;

    [HideInInspector] public PlayerMode CurrentMode = PlayerMode.Cube;

    private int EnemyLayer;
    private Rigidbody2D Rigidbody2D;
    private AudioSource AudioSource;
    private SpriteRenderer SpriteRenderer;
    private float OriginalGravityScale;

    private bool Jump;
    [HideInInspector] public bool Dead;
    private float LastTimeParticle;
    private bool WasGround;
    private int MapIndex;

    private bool StopCheckActive = false;

    private IEnumerator EnableStopCheck()
    {
        yield return new WaitForSeconds(0.5f);
        StopCheckActive = true;
    }

    private void Awake()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        AudioSource = GetComponent<AudioSource>();
        SpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        EnemyLayer = LayerMask.NameToLayer("Enemy");
        OriginalGravityScale = Rigidbody2D.gravityScale;
    }

    private void Update()
    {
        if (Dead) return;

        if (CurrentMode == PlayerMode.Cube)
            HandleCubeUpdate();
        else
            HandleShipUpdate();

        if (StopCheckActive && Rigidbody2D.linearVelocity.x <= 0 && !Dead)
            Die();
    }
    public void Start()
    {
        StartCoroutine(EnableStopCheck());
    }
    private void HandleCubeUpdate()
    {
        bool ground = Physics2D.Raycast(GroundCheck.transform.position, Vector2.down, 0.05f);

        if (ground)
        {
            Quaternion rot = CubeVisual.rotation;
            rot.z = 0.0f;
            CubeVisual.rotation = rot;

            if (LastTimeParticle + TimeBetweenParticles < Time.time)
            {
                GroundParticles.Emit(1);
                LastTimeParticle = Time.time;
            }

            if (!WasGround)
                CameraStress.InduceStress(0.05f);
        }
        else
        {
            CubeVisual.Rotate(Vector3.back * RotationSpeed * Time.deltaTime);
        }

        Jump = ground && (Jump || IsInput());
        WasGround = ground;
    }

    private void HandleShipUpdate()
    {
        if (ShipVisual != null)
        {
            float targetAngle;
            if (IsInput())
                targetAngle = 35f;
            else
                targetAngle = -35f;

            ShipVisual.localRotation = Quaternion.Lerp(
                ShipVisual.localRotation,
                Quaternion.Euler(0f, 0f, targetAngle),
                Time.deltaTime * 8f
            );
        }
    }

    private void FixedUpdate()
    {
        if (Dead)
        {
            Rigidbody2D.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 velocity = Rigidbody2D.linearVelocity;
        velocity.x = Speed * Time.fixedDeltaTime;
        Rigidbody2D.linearVelocity = velocity;

        if (CurrentMode == PlayerMode.Cube)
            HandleCubeFixedUpdate();
        else
            HandleShipFixedUpdate();
    }

    private void HandleCubeFixedUpdate()
    {
        if (Jump)
        {
            Rigidbody2D.AddForce(Vector3.up * JumpForce * Rigidbody2D.mass, ForceMode2D.Impulse);
            PlayJumpSound();
            Jump = false;
        }
    }

    private void HandleShipFixedUpdate()
    {
        if (IsInput())
        {
            Vector2 vel = Rigidbody2D.linearVelocity;
            vel.y = FlySpeed;
            Rigidbody2D.linearVelocity = vel;
        }
    }

    private void PlayJumpSound()
    {
        PlayerMovement[] players = FindObjectsOfType<PlayerMovement>(false);
        if (players.Length == 1)
        {
            AudioSource.PlayOneShot(JumpSound, 0.2f);
        }
        else
        {
            for (int i = 0; i < players.Length; ++i)
            {
                if (!players[i].Dead)
                {
                    if (players[i] == this) AudioSource.PlayOneShot(JumpSound, 0.2f);
                    break;
                }
            }
        }
    }

    public void SetMode(PlayerMode newMode)
    {
        CurrentMode = newMode;

        if (CurrentMode == PlayerMode.Cube)
        {
            Rigidbody2D.gravityScale = OriginalGravityScale;
            CubeVisualObject.SetActive(true);
            ShipVisualObject.SetActive(false);
        }
        else
        {
            Rigidbody2D.gravityScale = ShipGravityScale;
            CubeVisualObject.SetActive(false);
            ShipVisualObject.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == EnemyLayer)
            Die();
    }

    public void Die()
    {
        Dead = true;

        if (CurrentMode == PlayerMode.Cube && CubeVisualObject != null)
            CubeVisualObject.SetActive(false);
        else if (ShipVisualObject != null)
            ShipVisualObject.SetActive(false);

        DeadParticles.Play();
        CameraStress.InduceStress(1.0f);
        GameManager.Instance.NotifyDead(MapIndex);
        AudioSource.PlayOneShot(DeathSound, 0.7f);
    }

    public void SetMapIndex(int index)
    {
        MapIndex = index;
    }

    private bool IsInput()
    {
        return Input.GetKey(KeyCode.Space) ||
               Input.GetKey(KeyCode.W) ||
               Input.GetKey(KeyCode.UpArrow) ||
               Input.touchCount > 0;
    }
}