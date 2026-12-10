using UnityEngine;

public enum DestroyType { None = -1, Collision, Indestructible, }
public enum AttackType { Single, Multiple, }

public class ProjectileCollision2D : MonoBehaviour
{
    [SerializeField]
    private SkillElement element;
    [SerializeField]
    private DestroyType destroyType = DestroyType.None;
    [SerializeField]
    private AttackType attackType = AttackType.Single;
    [SerializeField]
    private bool isIgnoreWall = false;

    private EntityBase target;
    private float damage;

    public void Setup(EntityBase target, float damage)
    {
        this.target = target;
        this.damage = damage;
    }

    public void SetTarget(EntityBase target) => this.target = target;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wall") && isIgnoreWall == false)
        {
            gameObject.SetActive(false);
        }
        else if (collision.CompareTag("Enemy") &&
            collision.TryGetComponent<EntityBase>(out var entity))
        {
            if (attackType == AttackType.Single && entity != target) return;

            HitEffectManager.Instance.PlayHitEffect(element, entity.MiddlePoint, damage);
            //if (hitEffect != null)
            //{
            //    Instantiate(hitEffect, collision.transform.position, Quaternion.identity);
            //}
            //if (damageText != null)
            //{
            //    UIDamageText clone = Instantiate(damageText, collision.transform.position, Quaternion.identity);
            //    clone.Setup(damage.ToString("F0"), Color.white);
            //}

            entity.TakeDamage(damage);

            if (destroyType == DestroyType.Collision)
            {
                gameObject.SetActive(false);
            }
        }

    }
}

