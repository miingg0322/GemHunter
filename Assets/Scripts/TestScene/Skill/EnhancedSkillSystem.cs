using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnhancedSkillSystem : MonoBehaviour
{
    [SerializeField]
    private SkillGad skillGad;
    [SerializeField]
    private Transform skillSpawnPoint;
    [SerializeField]
    private UISkillSlots uiSkillSlots;
    [SerializeField]
    private UISelectSkill uiSelectSkill;
    [SerializeField]
    private GameController gameController;

    private PlayerBase owner;

    public bool IsSelectSkill { get; private set; } = false;
    // 공격 스킬
    private Dictionary<SkillElement, List<SkillBase>> skillListDict = new Dictionary<SkillElement, List<SkillBase>>();
    // 버프 스킬
    private Dictionary<SkillElement, int> elementalCounts = new Dictionary<SkillElement, int>();
    private Dictionary<SkillElement, SkillBase> elementalSkills = new Dictionary<SkillElement, SkillBase>();

    public event Action<SkillBase> OnSkillFound;
    public event Action<Dictionary<SkillElement, List<SkillBase>>, bool> OnUpdateAllSkill;


    private void Awake()
    {
        owner = GetComponent<PlayerBase>();
        //skillGad.Setup(owner, skillSpawnPoint);

        Utils.InitEnumListDictionary(skillListDict, SkillElement.None, SkillElement.Count);

        var skillTemplates = Resources.LoadAll<SkillTemplate>("Skills/").ToDictionary(
            item => item.name, item => item);
        foreach (var skillTemplate in skillTemplates)
        {
            SkillBase skill = null;
            if (skillTemplate.Value.skillType.Equals(SkillType.Buff))
                skill = new SkillBuff();
            else if (skillTemplate.Value.skillType.Equals(SkillType.Emission))
                skill = new SkillEmission();
            else if (skillTemplate.Value.skillType.Equals(SkillType.Sustained))
                skill = new SkillSustained();
            else if (skillTemplate.Value.skillType.Equals(SkillType.Global))
                skill = new SkillGlobal();

            skill.Setup(skillTemplate.Value, owner, skillSpawnPoint);

            if(skillListDict.TryGetValue(skill.Element, out List<SkillBase> list))
            {
                list.Add(skill);                
            }

            Logger.Log($"[{skill.SkillName}]");

        }
        var eSkillDict = Resources.LoadAll<SkillTemplate>("ElementalSkills/").
            ToDictionary(item => item.name, item => item);
        foreach (var skillTemplate in eSkillDict)
        {
            SkillBase skill = new SkillBuff();
            skill.Setup(skillTemplate.Value, owner, skillSpawnPoint);

            elementalCounts.Add(skillTemplate.Value.element, 0);
            elementalSkills.Add(skillTemplate.Value.element, skill);

            Logger.Log($"{skillTemplate.Value.element}, {skillTemplate.Value.skillName}");
        }
        uiSkillSlots.SetupSkillIcons(skillListDict);
        foreach (ElementSkillSlot skillSlots in uiSkillSlots.ElementSkillSlotList)
        {
            foreach (UISkillIconSlot uiSkillIconSlot in skillSlots.uiSkillIconSlots)
            {
                uiSkillIconSlot.OnSkillIconSlotClick += TryGetSkill;
            }
        }
        OnSkillFound += uiSkillSlots.ApplySkillData;
        OnUpdateAllSkill += uiSkillSlots.UpdateAllSkill;
    }

    void Update()
    {
        // test
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            StartSelectSkill();
        if (owner.Target == null || owner.IsMoved) return;

        //skillGad.OnSkill();

        foreach (var pair in skillListDict)
        {
            foreach (SkillBase skill in pair.Value)
            {
                if (skill.CurrentLevel == 0) continue;
                //Debug.Log($"{skill.SkillName} ::: {skill.CurrentLevel}");
                skill.OnSkill();
            }
        }

        foreach (var pair in skillListDict)
        {
            foreach(SkillBase skill in pair.Value)
            {
                skill.IsSkillAvailable();
            }
        }
    }

    public void LevelUp(SkillBase skill, int level = 1)
    {
        if (skillListDict[skill.Element].Contains(skill))
        {         
            uiSkillSlots.LevelUp(skill, skill.EnhancedTryLevelUp(level));
            Logger.Log($"Level Up [{skill.SkillName}] {skill.Element}, Lv.{skill.CurrentLevel}");

            // 스킬 레벨업 시 해당 스킬의 속성레벨의 합을 증가
            // 그 값이 3의 배수가 될 때마다 속성 보너스 스킬 레벨 증가
            elementalCounts[skill.Element] += level;
            if (elementalCounts[skill.Element] % 3 == 0)
            {
                elementalSkills[skill.Element].EnhancedTryLevelUp(elementalCounts[skill.Element] / 3);
                uiSkillSlots.LevelUp(elementalSkills[skill.Element]);
                Logger.Log($"{skill.Element} Lv. {elementalSkills[skill.Element].CurrentLevel}");
            }
        }
    }

    public void StartSelectSkill()
    {
        IsSelectSkill = true;
        gameController.SetTimeSclae(0);

        //var randomSkills = GetRandomSkills(skillListsByElement, 3);

        //uiSelectSkill.StartSelectSkillUI(this, randomSkills.ToArray());
    }

    private List<SkillBase> GetRandomSkills(Dictionary<string, SkillBase> skills, int count = 3)
    {
        var values = new List<SkillBase>(skills.Values.Where(skill => !skill.IsMaxLevel)).ToList();
        var randomSkills = new List<SkillBase>();

        count = values.Count == 0 ? 0 : count;
        if (count == 0) return null;

        for (int i = 0; i < count; i++)
        {
            int index = UnityEngine.Random.Range(0, values.Count);

            randomSkills.Add(values[index]);
            values.RemoveAt(index);
        }

        Logger.Log($"선택 가능한 3개의 스킬\n{randomSkills[0].SkillName}," +
            $"{randomSkills[1].SkillName}, {randomSkills[2].SkillName}");

        return randomSkills;
    }

    public void EndSelectSkill(SkillBase skill)
    {
        LevelUp(skill);
        uiSelectSkill.EndSelectSkillUI();
        gameController.SetTimeSclae(1);
        IsSelectSkill = false;
    }

    private bool TryGetSkillByElementSkillName(SkillElement element, string skillName, out SkillBase foundSkill)
    {
        foreach (SkillBase skill in skillListDict[element])
        {
            //Debug.Log($"{skill.SkillName} {skillName}");
            if (skill.SkillName.Equals(skillName))
            {
                foundSkill = skill;
                return true;
            }
        }
        foundSkill = null;
        return false;
    }

    private void TryGetSkill(SkillElement element, string skillName)
    {
        if(TryGetSkillByElementSkillName(element, skillName, out SkillBase foundSkill))
        {
            //Debug.Log($"SkillFound : {foundSkill.SkillName}");

            OnSkillFound?.Invoke(foundSkill);
        }
    }
    
    public void OnAllSkillUpdateButton(bool isReset = false)
    {
        OnUpdateAllSkill?.Invoke(skillListDict, isReset);
    }

}
