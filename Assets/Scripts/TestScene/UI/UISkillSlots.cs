using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ElementSkillSlot
{
    public SkillElement element;
    public List<UISkillIconSlot> uiSkillIconSlots;
}

public class UISkillSlots : MonoBehaviour
{
    [SerializeField]
    private SkillLevelChanger skillLevelChanger;
    [SerializeField]
    private List<ElementSkillSlot> elementSkillSlotList = new List<ElementSkillSlot>();

    public IReadOnlyList<ElementSkillSlot> ElementSkillSlotList => elementSkillSlotList;

    private void OnEnable()
    {
        skillLevelChanger.OnSkillChange += TargetSkillLevelUp;
    }

    private bool TryGetSkillIconSlot(SkillBase skill, out UISkillIconSlot skillIconSlot)
    {
        List<UISkillIconSlot> slotList = elementSkillSlotList[(int)skill.Element - 
            Constants.SkillElementOffset].uiSkillIconSlots;
        foreach (UISkillIconSlot slot in slotList)
        {
            if(slot.SkillName.Equals(skill.SkillName))
            {
                skillIconSlot = slot;
                return true;
            }
        }
        skillIconSlot = null;

        return false;
    }

    public void SetupSkillIcons(Dictionary<SkillElement, List<SkillBase>> skillListsByElement)
    {
        foreach (ElementSkillSlot elementSlot in elementSkillSlotList)
        {
             List<SkillBase> skillListByElement = skillListsByElement[elementSlot.element];
            for (int i = 0; i < elementSlot.uiSkillIconSlots.Count; i++)
            {
                elementSlot.uiSkillIconSlots[i].Setup(skillListByElement[i]);
            }
        }
    }

    public void LevelUp(SkillBase skill, int level = 1)
    {
        if(TryGetSkillIconSlot(skill, out UISkillIconSlot iconSlot))
        {
            iconSlot.LevelUp(level);
        }
    }

    public void TargetSkillLevelUp(SkillBase targetSkill)
    {
        if (TryGetSkillIconSlot(targetSkill, out UISkillIconSlot iconSlot))
        {
            iconSlot.LevelUp(targetSkill.CurrentLevel);
        }
    }

    public void ApplySkillData(SkillBase skill)
    {
        if(skillLevelChanger != null)
        {
            skillLevelChanger.Setup(skill);
            skillLevelChanger.gameObject.SetActive(true);
        }
    }

    public void UpdateAllSkill(Dictionary<SkillElement, List<SkillBase>> skillListDict, bool isReset)
    {
        skillLevelChanger.ChangeAllSkillLevel(skillListDict, isReset);
    }

}
