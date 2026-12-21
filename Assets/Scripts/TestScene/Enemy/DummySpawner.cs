using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class DummySpawner : MonoBehaviour, ISpawner
{
    [SerializeField]
    private Tilemap tilemap;
    [SerializeField]
    private Transform playerTransform;

    [SerializeField]
    private Toggle poolToggle;
    [SerializeField]
    private Toggle linearToggle;
    [SerializeField]
    private TMP_InputField enemyCountInput;

    [SerializeField]
    private GameObject enemyPrefab;
    [SerializeField]
    private List<EntityBase> enemies = new List<EntityBase>();
    [SerializeField]
    private List<Vector3Int> spawnPoints = new List<Vector3Int>();
    private MemoryPool<DummySpawner> enemyPool;

    public IReadOnlyList<EntityBase> Enemies => enemies;


    private void Awake()
    {
        tilemap.CompressBounds();
        GetSpawnPoints();
    }

    private void GetSpawnPoints()
    {
        Vector3Int playerPos = tilemap.WorldToCell(playerTransform.position);
        //Debug.Log(playerPos);
        //Debug.Log(tilemap.cellBounds.max.y);
        for(int y = playerPos.y + 2; y< tilemap.cellBounds.max.y; y++)
        {
            Vector3Int spawnPoint = new Vector3Int(playerPos.x, y);
            spawnPoints.Add(spawnPoint);
            //Debug.Log(spawnPoint);
        }

    }

    private int GetInputEnemyCount()
    {
        int enemyCount = 0;
        int.TryParse(enemyCountInput.text, out enemyCount);

        return enemyCount;
    }

    private void SpawnEnemiesOnePoint(int count)
    {
        if (poolToggle.isOn)
        {
            // 초과분 만큼 비활성화
            if (count <= enemyPool.ActiveCount)
            {
                int removeCount = enemyPool.ActiveCount - count;
                for (int i = 0; i < removeCount; i++)
                {
                    enemyPool.DeactivatePoolItem(enemies[0].gameObject);
                    enemies.RemoveAt(0);
                }
                return;
            }

            // 필요한 만큼만 활성화
            int addCount = count - enemyPool.ActiveCount;
            for (int i = 0; i < addCount; i++)
            {
                GameObject poolObject = enemyPool.ActivatePoolItem(spawnPoints[0], transform);
                enemies.Add(poolObject.GetComponent<EntityBase>());
            }
        }
        else
        {
            for (int i = 0; i < count; i++)
            {
                GameObject clone = Instantiate(enemyPrefab, spawnPoints[0], Quaternion.identity, transform);
                enemies.Add(clone.GetComponent<EntityBase>());
            }
        }
    }

    private void SpawnEnemiesLinear(int count)
    {
        int spawnIndex = 0;
        if (poolToggle.isOn)
        {
            // 초과분 만큼 비활성화
            if (count <= enemyPool.ActiveCount)
            {
                int removeCount = enemyPool.ActiveCount - count;
                for (int i = 0; i < removeCount; i++)
                {
                    enemyPool.DeactivatePoolItem(enemies[0].gameObject);
                    enemies.RemoveAt(0);
                }
                return;
            }

            // 필요한 만큼만 활성화
            int addCount = count - enemyPool.ActiveCount;
            for (int i = 0; i < addCount; i++)
            {
                GameObject poolObject = enemyPool.ActivatePoolItem(spawnPoints[spawnIndex++], transform);
                enemies.Add(poolObject.GetComponent<EntityBase>());
                if (spawnIndex % spawnPoints.Count == 0)
                    spawnIndex = 0;
            }
        }
        else
        {
            for (int i = 0; i < count; i++)
            {
                GameObject clone = Instantiate(enemyPrefab, spawnPoints[spawnIndex++], Quaternion.identity, transform);
                enemies.Add(clone.GetComponent<EntityBase>());
                if (spawnIndex % spawnPoints.Count == 0)
                    spawnIndex = 0;
            }
        }

    }

    public void SpawnEnemies()
    {
        int count = GetInputEnemyCount();
        if (count == 0) return;
        if (enemyPool == null)
            enemyPool = new MemoryPool<DummySpawner>(enemyPrefab);

        InitEnemies();

        if (linearToggle.isOn)
        {
            SpawnEnemiesLinear(count);
        }
        else
        {
            SpawnEnemiesOnePoint(count);
        }
    }

    // 초기화
    private void InitEnemies()
    {            
        // 직전 생성이 Pool인 경우
        if(enemyPool.MaxCount > 0)
        {
            if (poolToggle.isOn)
            {
                enemyPool.DeactivateAllPoolItems();                
            }
            else
            {
                enemies.Clear();
                enemyPool.DestroyObjects();
            }
            return;
        }

        // 직전 생성이 Pool이 아닌 경우
        if(enemies.Count> 0)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                Destroy(enemies[i].gameObject);
            }
            enemies.Clear();
        }
    }

    // 오브젝트 모두 제거
    public void ResetEnemies()
    {
        enemyPool.DestroyObjects();
        if (enemies.Count > 0)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                Destroy(enemies[i].gameObject);
            }
        }
        enemies.Clear();
    }

}
