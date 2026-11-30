using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Player : Character
{
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField] private int score;
    [SerializeField] private GameObject bulletPrefab;
    private Rigidbody2D rb;

    private Vector2 moveDir;
    private Vector2 lastDir = Vector2.right;
    private float shootTimer;

    private float buffTimeLeft = 0f;
    private float buffAmount = 0f;
    [SerializeField] private float maxBuffTime = 15f;

    [Header("Related to Item")]
    public bool isPlayerLowHPGuaranteeDropped = true;
    [SerializeField] private float guaranteeCooldown;
    [SerializeField] private float time;

    // Animation
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private Animator animator;
    private float xPositionLastFrame;

    [Header("Aim")]
    [SerializeField] private Transform firePoint;
    private Vector2 aimDir = Vector2.right;
    private Camera cam;
    private bool facingLeft;
    private Vector3 gunPivotStartPos;

    [Header("HP Bar")]
    [SerializeField] private Slider slider;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        Time.timeScale = 1f;

        cam = Camera.main;

        if (firePoint != null)
            gunPivotStartPos = firePoint.localPosition;
    }

    void Update()
    {
        Movement();
        Aim();
        GuaranteeHealDropChecker();

        // ยิงอัตโนมัติ
        shootTimer += Time.deltaTime;
        if (shootTimer >= attackSpeed)
        {
            shootTimer = 0f;
            Shoot();
        }

        if (buffTimeLeft > 0f)
        {
            buffTimeLeft -= Time.deltaTime;
            if (buffTimeLeft <= 0f)
            {
                buffTimeLeft = 0f;
                attackSpeed += buffAmount;
                buffAmount = 0f;
            }
        }

        HpUpdate();
        FlipCharaterX();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDir * speed;
    }

    public void Movement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        moveDir = new Vector2(x, y).normalized;

        if (moveDir != Vector2.zero)
            lastDir = moveDir;

        // เรียกใช้อนิเมชั่นเดิน
        if (animator != null)
        {
            animator.SetBool("Isrunning",moveDir != Vector2.zero);
        }
    }

    private void Aim()
    {
        Vector2 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);

        float dx = mouseWorld.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.05f)
            facingLeft = dx < 0;

        if (firePoint != null)
        {
            float x = Mathf.Abs(gunPivotStartPos.x);
            firePoint.localPosition = new Vector3(
                facingLeft ? -x : x, gunPivotStartPos.y, gunPivotStartPos.z);
        }

        Vector2 origin = firePoint != null ? (Vector2)firePoint.position : (Vector2)transform.position;
        Vector2 dir = mouseWorld - origin;
        if (dir.sqrMagnitude > 0.0001f)
            aimDir = dir.normalized;

        if (firePoint != null)
        {
            float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
            firePoint.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    public void Shoot()
    {
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;

        GameObject b = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        b.GetComponent<Bullet>().Init(aimDir, damage, this);

        AudioManager.Instance.PlayShoot();
    }

    //ยิงไปที่ Enemy ที่ใกล้ที่สุด
    //public void Shoot()
    //{
    //    Enemy nearest = EnemyManager.Instance.FindNearest(transform.position);
    //    if (nearest == null) return;   // ไม่มี enemy ก็ไม่ยิง

    //    Vector2 dir = (nearest.transform.position - transform.position).normalized;
    //    GameObject b = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
    //    b.GetComponent<Bullet>().Init(dir, damage, this);
    //}

    public void Heal(int healAmout)
    {
        currentHP = Mathf.Min(currentHP + healAmout, MaxHP);
        Debug.Log("Heal! HP: " + currentHP);
    }

    public void AddSpeed(float speedAmout, float duration)
    {
        if (buffTimeLeft <= 0f)
        {
            buffAmount = speedAmout;
            attackSpeed -= buffAmount;
        }
        buffTimeLeft = Mathf.Min(buffTimeLeft + duration, maxBuffTime);
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);

        if (ScoreUI.Instance != null)
        {
            ScoreUI.Instance.UpdateScore(score);
        }
    }

    protected override void Die()
    {
        Debug.Log("Game Over! Score: " + score);

        if (GameOverUI.Instance != null)
            GameOverUI.Instance.Show(score);
        Time.timeScale = 0.0f;
    }

    private void GuaranteeHealDropChecker()
    {
        if (time < guaranteeCooldown)
        {
            time += Time.deltaTime;
            return;
        }

        if (currentHP < 20 && isPlayerLowHPGuaranteeDropped)
        {
            Debug.Log("Reset Cooldown");
            isPlayerLowHPGuaranteeDropped = false;
            time = 0;
        }
    }

    // ให้ player หันซ้ายขวา
    private void FlipCharaterX()
    {
        SpriteRenderer.flipX = facingLeft;
    }

    private void HpUpdate()
    {
        slider.maxValue = MaxHP;
        slider.value = currentHP;
    }
}