using UnityEngine;

public class SkillGlobal : SkillBase
{
    public override void OnLevelUp(int levelToChange)
    {
        base.UpdateStats(levelToChange);
    }

    public override void OnSkill()
    {
        if (isSkillAvailable)
        {
            GameObject projectile = GameObject.Instantiate(skillTemplate.projectile,
                spawnPoint.position, Quaternion.identity);
            projectile.GetComponent<ProjectileGlobal>().
                Setup(this, CalculateDamage());

            isSkillAvailable = false;
            currentCooldownTime = Time.time;
        }
    }
}
