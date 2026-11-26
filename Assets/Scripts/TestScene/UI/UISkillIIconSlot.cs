using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(UISkillIcon))]
public class UISkillIconSlot : MonoBehaviour
{
    [SerializeField]
    private UISkillIcon uiSkillIcon;

    private SkillElement element;
    private string skillName;
    private int skillLevel;

    public SkillElement Element => element;
    public string SkillName => skillName;

    public event Action<SkillElement, string> OnSkillIconSlotClick;

    public void Setup(SkillBase skill)
    {
        element = skill.Element;
        skillName = skill.SkillName;
        skillLevel = skill.CurrentLevel;
        uiSkillIcon.EnhancedSetup(skill.DisableIcon, skill.EnableIcon);
    }

    public void LevelUp(int currentLevel)
    {
        skillLevel = currentLevel;
        uiSkillIcon.EnhancedLevelUp(currentLevel);
    }

    public void OnClickUISkillIconSlot()
    {
        OnSkillIconSlotClick?.Invoke(Element, SkillName);
    }
}
