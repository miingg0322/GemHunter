using UnityEngine;

public class HitEffect : MonoBehaviour
{
    [SerializeField]
    private SkillElement element;
    [SerializeField]
    private ParticleSystem particle;

    private void OnDisable()
    {
        if (HitEffectManager.Instance == null)
            return;
        HitEffectManager.Instance.DeactivateHitEffect(gameObject, element);
    }

    public void Play()
    {
        particle.Clear();
        gameObject.SetActive(true);
        particle.Play();
    }
}
