using System.Collections.Generic;
using UnityEngine;

public class SkillSustained : SkillBase
{
    private float distanceToPlayer = 2f;
    private Transform parent;
    private List<GameObject> pickaxs = new List<GameObject>();

    public override void Setup(SkillTemplate skillTemplate, PlayerBase owner, Transform spawnPoint = null)
    {
        base.Setup(skillTemplate, owner, spawnPoint);

        //parent = GameObject.Find("Pickaxs").transform;
        parent = owner.Pickaxs;
    }

    public override void OnLevelUp(int levelToChange)
    {
        int resultLevel = currentLevel + levelToChange;
        if (currentLevel < 1 && resultLevel >= 1)
        {
            AddPickax((int)GetStat(StatType.ProjectileCount).Value);
            ArrangePickaxs(GetActivePickaxs());
        }

        UpdateStats(levelToChange);

        if (resultLevel == 0)
        {
            DeactivatePickaxs();
            ArrangePickaxs(GetActivePickaxs());
        }
    }

    private void AddPickax(int count)
    {
        // 이미 생성한 곡괭이 있는 경우
        if(pickaxs.Count > 0)
        {
            foreach (var pickax in pickaxs)
            {
                pickax.SetActive(true);
            }
            return;
        }

        // 새롭게 생성
        for (int i = 0; i < count; i++)
        {
            GameObject clone = GameObject.Instantiate(skillTemplate.projectile, parent);
            clone.GetComponent<ProjectileCollision2D>().Setup(null, CalculateDamage());
            pickaxs.Add(clone);
        }
    }

    private void ArrangePickaxs(List<GameObject> pickaxs)
    {
        int pickaxCount = pickaxs.Count;
        for (int i = 0; i < pickaxCount; i++)
        {
            float angle = (360 / pickaxCount) * i;
            Vector3 position = Utils.GetPositionFromAngle(distanceToPlayer, angle);
            pickaxs[i].transform.position = parent.position + position;
        }
    }

    // 활성화된 곡괭이들만 찾아서 반환
    private List<GameObject> GetActivePickaxs()
    {
        List<GameObject> activePickax = new List<GameObject>(); 
        
        foreach (Transform pickax in parent)
        {
            if (pickax.gameObject.activeSelf)
                activePickax.Add(pickax.gameObject);
        }

        return activePickax;
    }

    private void DeactivatePickaxs()
    {
        foreach (GameObject pickax in pickaxs)
            pickax.SetActive(false);
    }

    internal override void UpdateStats(int levelToChange)
    {
        base.UpdateStats(levelToChange);

        foreach (GameObject pickax in pickaxs)
        {
            pickax.GetComponent<ProjectileCollision2D>().Setup(
                null, CalculateDamage());
        }
    }

    public override void OnSkill() { }
}
