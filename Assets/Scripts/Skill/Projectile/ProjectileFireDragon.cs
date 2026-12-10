using System.Collections.Generic;
using UnityEngine;

public class ProjectileFireDragon : ProjectileGlobal
{
    [SerializeField]
    private StageData stageData;
    [SerializeField]
    private SpriteRenderer spriteRenderer;

    private float weight = 14f;
    private float distancePerSecond = 20;
    private float moveTime;
    private float t = 0f;
    private Vector3 start, end;
    private Vector2Int min, max;
    private List<EntityBase> entities;
    private List<List<EntityBase>> sortedEntityList;
    [SerializeField]
    private int currentOffset = -1;


    public override void Setup(SkillBase skillBase, float damage)
    {
        base.Setup(skillBase, damage);

        start = new Vector3(0, stageData.CameraLimitMin.y - weight, 0);
        end = new Vector3(0, stageData.CameraLimitMax.y + weight, 0);
        transform.position = start;
        t = 0;
        spriteRenderer.enabled = true;
        // 맵 크기가 다르더라도 이동시간 같도록 설정
        moveTime = Vector3.Distance(end, start) / distancePerSecond;

        // 적 모두 저장한 뒤 y가 낮은 순으로 정렬(가장 아래있는 적이 0번)
        entities = new List<EntityBase>(enemySpawner.Enemies);
        entities.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));

        if(sortedEntityList == null)
        {
            sortedEntityList = new List<List<EntityBase>>();

            min = Vector2Int.FloorToInt(stageData.CameraLimitMin);
            max = Vector2Int.FloorToInt(stageData.CameraLimitMax);

            int length = max.y - min.y + 1;

            for (int i = 0; i < length; i++)
                sortedEntityList.Add(new List<EntityBase>() { });
        }

        SortEnemyYpos();

    }

    public override void Process()
    {
        
        if (t < 1)
        {
            t += Time.deltaTime / moveTime;
            transform.localPosition = Vector3.Lerp(start, end, t);
        }
        else
        {
            spriteRenderer.enabled = false;
            if (entities.Count == 0) gameObject.SetActive(false);
        }

        if (entities.Count == 0) return;
        /*
        // 적 대미지 처리
        if (entities[0] == null) entities.RemoveAt(0);
        else
        {
            if (entities[0].transform.position.y <= transform.position.y)
            {
                TakeDamage(entities[0]);
                entities.RemoveAt(0);
            }
        }*/
        if(currentOffset >=0 && min.y + currentOffset <= transform.position.y)
        {
            foreach (EntityBase entity in sortedEntityList[currentOffset])
            {
                if(!entity.IsDead)
                    TakeDamage(entity);
            }

            currentOffset++;
            while (sortedEntityList[currentOffset].Count == 0)
            {
                currentOffset++;
                if (currentOffset == sortedEntityList.Count)
                {
                    ResetSortedEnemyList();
                    break;
                }                   
            }
        }


    }

    private void ResetSortedEnemyList()
    {
        entities.Clear();

        currentOffset = -1;
        if(sortedEntityList!=null && sortedEntityList.Count > 0)
        {
            foreach(List<EntityBase> list in sortedEntityList)
            {
                list.Clear();
            }
        }
    }

    private void SortEnemyYpos()
    {
        int offset = 0;
        foreach (EntityBase entity in entities)
        {
            while(!(entity.transform.position.y >= min.y + offset &&
                entity.transform.position.y <= min.y + offset + 1))
            {
                offset++;
            }
            if (currentOffset < 0)
                currentOffset = offset;

            sortedEntityList[offset].Add(entity);
        }
    }
}
