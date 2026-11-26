using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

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
    private UIValueChanger valueChanger;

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
            int levelChangeAmount = valueChanger.InputValue - targetSkill.CurrentLevel;
            targetSkill.EnhancedTryLevelUp(levelChangeAmount); 
            OnSkillChange?.Invoke(targetSkill);
            targetSkill = null;
            valueChanger.ResetInputValue();
        }
    }
}
