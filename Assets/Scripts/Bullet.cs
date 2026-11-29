using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector2 dir;
    [SerializeField] private int dmg;
    [SerializeField] private float bulletSpeed = 1;
    private Player owner;
    [SerializeField] private LayerMask wallLayer;

    public void Init(Vector2 direction, int damage, Player p)
    {
        dir = direction;
        dmg = damage;
        owner = p;

        transform.up = dir;
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.Translate(dir * bulletSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (owner != null && col.gameObject == owner.gameObject)
            return;

        if ((wallLayer.value & (1 << col.gameObject.layer)) != 0)
        {
            Destroy(gameObject);
            return;
        }

        Enemy e = col.GetComponent<Enemy>();
        if (e != null)
        {
            e.TakeDamage(dmg);
            Destroy(gameObject);
        }
    }
}