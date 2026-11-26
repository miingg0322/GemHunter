using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISkillIcon : MonoBehaviour
{
    [SerializeField]
    private Image skillIcon;
    [SerializeField]
    private TextMeshProUGUI skillLevel;

    private Sprite disableIcon;
    private Sprite enableIcon;


    public void Setup(Sprite defaultSprite, string skillName = "")
    {
        skillIcon.sprite = defaultSprite;
        skillLevel.text = "-";
    }

    public void LevelUp(int currentLevel, Sprite activeSprite)
    {
        skillIcon.sprite = activeSprite;
        skillLevel.text = currentLevel.ToString();
    }

    public void EnhancedSetup(Sprite disableIcon, Sprite enableIcon, int currentLevel = 0)
    {
        this.disableIcon = disableIcon;
        this.enableIcon = enableIcon;
        skillLevel.text = "-";
    }

    public void EnhancedLevelUp(int currentLevel)
    {
        if(currentLevel == 0)
        {
            skillIcon.sprite = disableIcon;
            skillLevel.text = "-";
        }
        else
        {
            skillIcon.sprite = enableIcon;
            skillLevel.text = currentLevel.ToString();
        }
    }
}
