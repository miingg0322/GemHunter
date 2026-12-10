using UnityEngine;

public class SkillGlobal : SkillBase
{
    private GameObject projectile;

    public override void OnLevelUp(int levelToChange)
    {
        base.UpdateStats(levelToChange);
        if(projectile == null)
        {
            projectile = GameObject.Instantiate(skillTemplate.projectile, spawnPoint.position, Quaternion.identity);
            projectile.SetActive(false);
        }
    }

    public override void OnSkill()
    {
        if (isSkillAvailable)
        {
            projectile.transform.position = spawnPoint.position;
            projectile.SetActive(true);
            projectile.GetComponent<ProjectileGlobal>().Setup(this, CalculateDamage());

            isSkillAvailable = false;
            currentCooldownTime = Time.time;
        }
    }
}
