using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance { get; set; }

    private float xAxis;
    [SerializeField] public float speed = 5f;
    [SerializeField] public float dashSpeed = 7f;
    [SerializeField] public float currentSpeed;
    [SerializeField] private Transform player;
    public static Transform playerPosRef;
    [SerializeField] private float jump_Force = 10f;
    [SerializeField] float boost = 1f;
    private float remainingSpeedTime = 0f;
    private Coroutine speedBoostCoroutine;

    [SerializeField] private bool speedBoost = false;
    Rigidbody2D rb;

    [SerializeField] private PlayerStatus playerStatus;
    private bool isDead = false;


    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;
        }

        if (player == null)
        {
            player = transform;
        }
        playerPosRef = player;

        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 1;
            rb.freezeRotation = true;
        }

    }

    private void Start()
    {
        currentSpeed = speed;    
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
        if (playerPosRef == player)
        {
            playerPosRef = null;
        }
    }

    private void Update()
    {
        if (Setting.instance.isPaused == true) return;


        if (playerStatus != null)
        {
            isDead = playerStatus.isDead;
        }
        if (isDead == true)
        {
            xAxis = 0f;
            return;
        }
        if (player == null || isDead == true) return;

        xAxis = Input.GetAxisRaw("Horizontal");


        if (Input.GetKeyDown(KeyCode.Space) && PlayerTriggered.instance != null && PlayerTriggered.instance.isGrounded)
        {
            Jump();
        }

        Flip();
    }


    private void FixedUpdate()
    {
        if (rb == null) return;

        rb.linearVelocity = new Vector2(xAxis * currentSpeed * boost, rb.linearVelocity.y);
    }

    private void Jump()
    {
        if (rb == null) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jump_Force);
    }

    private void Flip()
    {
        if (xAxis > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (xAxis < 0)
        {
            transform.rotation = Quaternion.Euler(0, -180, 0);
        }
    }

    public void speedBoost_long(float multiply)
    {
        if (speedBoost == true) return;
        boost = boost * multiply;
        speedBoost = true;
    }

    public void speedBoost_short(float multiply)
    {
        if (speedBoost == true) return;
        boost = boost * multiply;
        speedBoost = true;
    }


    private void down_speedBoost()
    {
        boost = 1f;
        speedBoost = false;
    }

    public void AddSpeedBoostTime(float durationToAdd)
    {
        // บวกเวลาเพิ่มเข้าไปในเวลาที่เหลืออยู่
        remainingSpeedTime += durationToAdd;

        // ถ้า Coroutine ยังไม่ทำงาน ให้เริ่มรันตัวเดียว
        if (speedBoostCoroutine == null)
        {
            speedBoostCoroutine = StartCoroutine(SpeedBoostTimerRoutine());
        }
    }

    private IEnumerator SpeedBoostTimerRoutine()
    {
        while (remainingSpeedTime > 0f)
        {
            remainingSpeedTime -= Time.deltaTime;
            yield return null;
        }

        remainingSpeedTime = 0f;
        speedBoostCoroutine = null;
        down_speedBoost();
    }
}