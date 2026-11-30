using UnityEngine;
using UnityEngine.AI;

public class Enemy : Character
{
    [SerializeField] private string enemyName;
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private float attackCooldown = 1f;

    [SerializeField] private int hpPerWave = 5;        // HP เพิ่มต่อ wave
    [SerializeField] private int wavesPerDamage = 2;   // ทุกกี่ wave ดาเมจ +1

    [SerializeField] private float speed;

    private NavMeshAgent agent;
    private Rigidbody2D rb;
    private Transform target;
    private float attackTimer;

    [Header("Item Setting")]
    [SerializeField] private int[] items;              // index ของ item ที่ดรอปได้
    [SerializeField] private GameObject[] itemPrefabs; // 0 = Heal, 1 = AttackSpeed

    

    [SerializeField] private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        target = GameObject.FindWithTag("Player").transform;

        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        EnemyManager.Instance.Register(this);
    }

    void Update()
    {
        agent.SetDestination(target.position);

        if (target == null) return;
        //ChaseMovement();
        Flip();
        attackTimer += Time.deltaTime;
    }

    public void ChaseMovement()
    {
        Vector2 moveDirection = ((Vector2)target.position - rb.position).normalized;
        rb.linearVelocity = moveDirection * speed;
    }

    public void Attack()
    {
        if (attackTimer < attackCooldown) return;
        attackTimer = 0f;
        target.GetComponent<Player>().TakeDamage(damage);
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
            Attack();
    }

    public void ScaleByWave(int wave)
    {
        int bonus = wave - 1;                  // wave 1 = ค่าปกติ ไม่เพิ่ม
        MaxHP += bonus * hpPerWave;
        currentHP = MaxHP;                     // เติมเลือดให้เต็มตาม MaxHP ใหม่
        damage += wavesPerDamage;    
    }

    public void DropItem()
    {
        int roll = Random.Range(0, 100);
        int count = Mathf.Min(items.Length, itemPrefabs.Length);
        int cumulative = 0;

        Player player = target.GetComponent<Player>();
        if (player.CurrentHP <= 20 && !player.isPlayerLowHPGuaranteeDropped)
        {
            Debug.Log("LowHP Guarantee Dropped");
            Instantiate(itemPrefabs[0], transform.position, Quaternion.identity);
          
            target.GetComponent<Player>().isPlayerLowHPGuaranteeDropped = true;
            return;
        }

        for (int i = 0; i < count; i++)
        {
            cumulative += items[i];                            
            if (roll < cumulative)
            {
                Instantiate(itemPrefabs[i], transform.position, Quaternion.identity);
                PlayDropSound();
                return;
            }
        }
    }

    private void PlayDropSound()
    {
        AudioManager.Instance.PlayDrop();
    }


    protected override void Die()
    {
        EnemyManager.Instance.Unregister(this);
        DropItem();
        target.GetComponent<Player>().AddScore(scoreValue);
        base.Die();
    }



    // ให้ enemy หันซ้ายขวา
    private void Flip()
    { 
        float dir = target.position.x - transform.position.x;
        if (dir > 0)
        {
            spriteRenderer.flipX = false;

        }
        else if (dir < 0)
        { 
            spriteRenderer.flipX=true;
        
        
        }
    
    
    }

}