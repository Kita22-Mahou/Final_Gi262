using UnityEngine;

public class ObjectSpawnPoint : MonoBehaviour
{
    [SerializeField] private ObjectSpawner spawner;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            spawner.spawnBlocked = this.transform;
        }
    }
}
