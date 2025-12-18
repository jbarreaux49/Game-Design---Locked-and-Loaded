using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillTreeController : MonoBehaviour
{
    [Header("Children")]
    [SerializeField] private GameObject skillTree;
    [SerializeField] private List<GameObject> lines;
    [SerializeField] private TMP_Text skillPointsText;

    [Header("Skills")]
    [SerializeField] private List<GameObject> skillList;
    [SerializeField] private PlayerSkills playerSkills;

    public void OpenSkillTreeMenu()
    {
        if (skillPointsText != null && playerSkills != null)
        {
            skillPointsText.text = ("SkillPoints: " + playerSkills.GetSkillPoints().ToString());
        }
        else
        {
            Debug.LogError("SkillPointsText or PlayerSkills is not assigned in OpenSkillTreeMenu.");
        }

        if (skillTree != null)
        {
            skillTree.SetActive(true);
        }
        else
        {
            Debug.LogError("SkillTree is not assigned.");
        }
    }


    // copied function from SpaceController
    public void RemoveAllTooltips() {  
        GameObject menuSystem = gameObject.transform.parent.gameObject;
        TooltipController[] tooltips = menuSystem.GetComponentsInChildren<TooltipController>();
        foreach (var tip in tooltips) {
            Destroy(tip.gameObject);
        }
    }

    public void CloseSkillTreeMenu() {
        RemoveAllTooltips();
        skillTree.SetActive(false);
    }

    public void UnlockSkill(int index)
    {
        RemoveAllTooltips();
        string name = skillList[index].GetComponent<Skill>().GetName();
        foreach (var skill in skillList)
        {
            Skill s = skill.GetComponent<Skill>();
            if (s.GetName() == name)
            {
                playerSkills.SetToolTipController(s.ToolTipContoller(playerSkills.GetSkillByName(name)));
                playerSkills.TryUnlockSkill(playerSkills.GetSkillByName(name));
                return;
            }
        }
    }
    
    private void PlayerSkills_OnSkillUnlocked(object sender, PlayerSkills.OnSkillUnlockedEventArgs e)
    {
        foreach (var skill in skillList)
        {
            Skill s = skill.GetComponent<Skill>();
            if (s.GetName() == e.skill.ToString())
            {
                skillPointsText.text = ("SkillPoints: " + playerSkills.GetSkillPoints().ToString());
                s.ChangeImageBackground();
            }
        }
    }

    public void SetPlayerSkills(PlayerSkills playerSkills)
    { 
        this.playerSkills = playerSkills;
        this.playerSkills.OnSkillUnlocked += PlayerSkills_OnSkillUnlocked;
    }

}
