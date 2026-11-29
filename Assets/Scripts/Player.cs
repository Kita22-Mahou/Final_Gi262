using UnityEngine;
using System.Collections;

public class Player : Character
{
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField] private int score;
    [SerializeField] private GameObject bulletPrefab;
    private Rigidbody2D rb;

    [Header("Aim")]
    [SerializeField] private Transform firePoint;
    private Vector2 aimDir = Vector2.right;
    private Camera cam;
    private bool facingLeft;
    private Vector3 gunPivotStartPos;

    private Vector2 moveDir;
    private float shootTimer;

    private float buffTimeLeft = 0f;
    private float buffAmount = 0f;
    [SerializeField] private float maxBuffTime = 15f;

    [Header("Related to Item")]
    public bool isPlayerLowHPGuaranteeDropped = true;
    [SerializeField] private float guaranteeCooldown;
    [SerializeField] private float time;

    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private Animator animator;
    private float xPositionLastFrame;


    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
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

        if (animator != null)
        {
            animator.SetBool("Isrunning", moveDir != Vector2.zero);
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
    }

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
    }

    protected override void Die()
    {
        Debug.Log("Game Over! Score: " + score);
        base.Die();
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

    // [แก้] ให้ player หันซ้ายขวาตามเมาส์ ใช้ facingLeft ตัวเดียวกับ GunPivot จึงหันไปพร้อมกัน
    private void FlipCharaterX()
    {
        SpriteRenderer.flipX = facingLeft;
    }
}
