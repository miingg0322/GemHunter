using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ElementEffect
{
    public SkillElement element;
    public GameObject hitEffect;
}

public struct LastEffectInfo
{
    public Vector2 lastPos;
    public float lastTime;

    public LastEffectInfo(Vector2 lastPos, float lastTime)
    {
        this.lastPos = lastPos;
        this.lastTime = lastTime;
    }
}

public class HitEffectManager : MonoBehaviour
{
    [SerializeField]
    private List<ElementEffect> hitEffectList = new List<ElementEffect>();
    [SerializeField]
    private GameObject damageTextPrefab;

    [SerializeField]
    private float nearRadius = 0.25f;
    [SerializeField]
    private float effectResetTime = 1f;

    private Dictionary<SkillElement, MemoryPool<HitEffect>> hitEffectPoolDict = 
        new Dictionary<SkillElement, MemoryPool<HitEffect>>();
    private MemoryPool<UIDamageText> damageTextPool;

    private Dictionary<SkillElement, LastEffectInfo> lastEffectInfoDict = new Dictionary<SkillElement, LastEffectInfo>();

    private static HitEffectManager instance;
    public static HitEffectManager Instance => instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }

        instance = this;

        foreach (var item in hitEffectList)
        {
            hitEffectPoolDict.Add(item.element, new MemoryPool<HitEffect>(item.hitEffect));
            lastEffectInfoDict.Add(item.element, new LastEffectInfo(Constants.NonePosition, -1f));
        }

        damageTextPool = new MemoryPool<UIDamageText>(damageTextPrefab);
    }

    public void PlayHitEffect(SkillElement element, Vector2 middlePoint, float damage)
    {
        LastEffectInfo lastEffectInfo = lastEffectInfoDict[element];

        // 이전 이펙트 재생 위치를 갖고 있고, effectResetTime 보다 재생한지 오래 되었다면 리셋
        if (!lastEffectInfo.lastPos.Equals(Constants.NonePosition) && 
            Time.time - lastEffectInfo.lastTime >= effectResetTime)
        {
            lastEffectInfo.lastPos = Constants.NonePosition;
            lastEffectInfoDict[element] = lastEffectInfo;
        }

        // 이전 이펙트 재생 위치가 없거나 이전 위치와 가깝지 않으면 이펙트 재생
        if (lastEffectInfo.lastPos.Equals(Constants.NonePosition) || !Utils.IsNear(lastEffectInfo.lastPos, middlePoint, nearRadius))
        {
            lastEffectInfoDict[element] = new LastEffectInfo(middlePoint, Time.time);
            HitEffect hitEffect = hitEffectPoolDict[element].ActivatePoolItemComponent(middlePoint, transform);
            hitEffect.Play();
        }

        UIDamageText uIDamageText = damageTextPool.ActivatePoolItemComponent(middlePoint, transform);
        uIDamageText.Setup(damage.ToString("F0"), Color.white);
    }

    public void DeactivateHitEffect(GameObject effect, SkillElement element)
    {
        hitEffectPoolDict[element].DeactivatePoolItem(effect);
    }

    public void DeactivateDamageText(GameObject damageText)
    {
        damageTextPool.DeactivatePoolItem(damageText);
    }

}
