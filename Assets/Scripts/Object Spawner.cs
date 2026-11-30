
using NavMeshPlus.Components;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawn Collision Check")]
    [SerializeField] private float spawnCheckRadius = 2f;
    [SerializeField] private int maxSpawnAttempts = 30;

    private Wave wave;

    [Header("Spawn Settings")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject[] objects;
    [SerializeField] private int spawnRange = 15;
    [SerializeField] private int wantedAmount;
    [SerializeField] private int spawnedObjectAmount = 0;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    private bool previousWaveState;

    [SerializeField] private NavMeshSurface navMeshSurface;

    private bool isBaked = true;
    private bool isFinished = true;

    private void Start()
    {
        wave = GetComponent<Wave>();
        previousWaveState = wave.isWaveStopped;
    }

    private void Update()
    {
        // ตรวจจับการเปลี่ยนจาก Wave ทำงาน -> Wave หยุด
        if (!previousWaveState && wave.isWaveStopped)
        {
            ResetSpawner();
        }

        // อัปเดตสถานะ Wave
        previousWaveState = wave.isWaveStopped;

        // Spawn Object เมื่อ Wave หยุด
        if (wave.isWaveStopped && spawnedObjectAmount < wantedAmount)
        {
            SpawnObjectNew();
        }

        if (spawnedObjectAmount == wantedAmount)
        {
            isFinished = true;
        }

        if (isFinished && !isBaked)
        {
            navMeshSurface.BuildNavMesh();
            isBaked = true;
        }
    }

    private void SpawnObjectNew()
    {
        int objectVariant = Random.Range(0, objects.Length);

        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            int randomPoint = Random.Range(0, spawnPoints.Length);

            Vector2 spawnPoint = spawnPoints[randomPoint].position;

            Collider2D[] colliders = Physics2D.OverlapCircleAll(
                spawnPoint,
                spawnCheckRadius
            );

            bool isBlocked = false;

            foreach (Collider2D col in colliders)
            {
                Transform current = col.transform;

                // ตรวจสอบ Tag ของตัวเองและ Parent
                while (current != null)
                {
                    if (current.CompareTag("Player"))
                    {
                        isBlocked = true;
                        break;
                    }

                    current = current.parent;
                }

                if (isBlocked)
                    break;
            }

            // ถ้ามี Player ให้สุ่มตำแหน่งใหม่
            if (isBlocked)
                continue;

            // ถ้าปลอดภัย ให้ Spawn
            GameObject obj = Instantiate(
                objects[objectVariant],
                spawnPoint,
                objects[objectVariant].transform.rotation,
                transform.parent
            );

            spawnedObjects.Add(obj);
            spawnedObjectAmount++;

            return;
        }

        Debug.LogWarning("Cannot find a safe spawn position!");
    }

    private void SpawnObject()
    {
        int posX = Random.Range(-spawnRange, spawnRange+1);
        int posY = Random.Range(-spawnRange, spawnRange+1);

        int objectVariant = Random.Range(0, objects.Length);
        Vector2 pos = new Vector2(posX, posY);

        GameObject obj = Instantiate(
            objects[objectVariant],
            pos,
            objects[objectVariant].transform.rotation,
            transform.parent
        );

        spawnedObjects.Add(obj);
        spawnedObjectAmount++;
    }

    private void DestroyOldObject()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        spawnedObjects.Clear();
    }

    private void ResetSpawner()
    {
        isBaked = false;
        isFinished = false;
        spawnedObjectAmount = 0;
        DestroyOldObject();
    }
}
