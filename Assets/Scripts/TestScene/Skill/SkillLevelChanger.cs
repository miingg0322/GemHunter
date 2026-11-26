using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillLevelChanger : MonoBehaviour
{
    [SerializeField]
    private Image skillIcon;
    [SerializeField]
    private TMP_Text skillName;
    [SerializeField]
    private TMP_Text skillDescription;
    [SerializeField]
    private TMP_Text currentLevel;
    [SerializeField]
    private UIValueChanger oneSkillValueChanger;
    [SerializeField]
    private UIValueChanger allSkillValueChanger;

    private SkillBase targetSkill;

    public event Action<SkillBase> OnSkillChange;

    public void Setup(SkillBase skill)
    {
        int cutIndex = currentLevel.text.LastIndexOf(' ');

        currentLevel.text = $"{currentLevel.text.Substring(0, cutIndex)} {skill.CurrentLevel.ToString()}";
        skillIcon.sprite = skill.EnableIcon;
        skillName.text = skill.SkillName;
        skillDescription.text = skill.Description;
        targetSkill = skill;
    }

    public void ChangeSkillLevel()
    {
        if(targetSkill != null)
        {
            int levelChangeAmount = oneSkillValueChanger.InputValue - targetSkill.CurrentLevel;
            targetSkill.EnhancedTryLevelUp(levelChangeAmount); 
            OnSkillChange?.Invoke(targetSkill);
            targetSkill = null;
            oneSkillValueChanger.ResetInputValue();
        }
    }

    public void ChangeAllSkillLevel(Dictionary<SkillElement, List<SkillBase>> skillListDict, bool isReset)
    {
        int levelChangeAmount = 0;

        foreach (var pair in skillListDict)
        {
            foreach (SkillBase skill in pair.Value)
            {
                levelChangeAmount = isReset ? -skill.CurrentLevel : allSkillValueChanger.InputValue - skill.CurrentLevel;
                skill.EnhancedTryLevelUp(levelChangeAmount);
                OnSkillChange?.Invoke(skill);
            }
        }
    }
}
