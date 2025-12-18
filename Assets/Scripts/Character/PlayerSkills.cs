using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;

using UnityEngine;

public class PlayerSkills
{

    private int skillPoints;

    private TooltipController tooltip;

    public event EventHandler<OnSkillUnlockedEventArgs> OnSkillUnlocked;
    public class OnSkillUnlockedEventArgs : EventArgs
    {
        public Skills skill;
    }

    public enum Skills
    {
        None,
        Health_1,
        Health_2,
        Speed,
        Damage
    }

    private List<Skills> unlockedSkills;

    public PlayerSkills()
    {
        unlockedSkills = new List<Skills>();
        skillPoints = 0;
    }

    private void UnlockSkills(Skills skill)
    {
        if (!IsUnlocked(skill))
        {
            unlockedSkills.Add(skill);
            skillPoints--;
            OnSkillUnlocked?.Invoke(this, new OnSkillUnlockedEventArgs { skill = skill });
        }
    }


    public bool TryUnlockSkill(Skills skill)
    {
        if (skillPoints > 0 && !IsUnlocked(skill))
        {
            if (CanUnlock(skill))
            {
                UnlockSkills(skill);

                return true;
            }
            else
            {
                Debug.Log($"Requiremente not Fullfilled {SkillRequirement(skill).ToString()}");
                DisplayToolTip($"Requiremente not Fullfilled {SkillRequirement(skill).ToString()}", tooltip);
                return false;
            }
        }
        if (IsUnlocked(skill))
        {
            DisplayToolTip("Skill already unlocked",tooltip);
            return false;
        }
        Debug.Log("Not Enough SkillPoints");
        DisplayToolTip("Not Enough SkillPoints",tooltip);
        return false;
    }

    private Skills SkillRequirement(Skills skill)
    {
        switch (skill)
        {
            case Skills.Health_2: return Skills.Health_1;
        }   
        return Skills.None;
    }

    public bool CanUnlock(Skills skill)
    {
        Skills skillRequirement = SkillRequirement(skill);

        if (skillRequirement != Skills.None)
        {
            if (IsUnlocked(skillRequirement))
            {
                return true;
            }
        }
        else
        {
            return true;
        }
        return false;
    }

    public bool IsUnlocked(Skills skill)
    {  return unlockedSkills.Contains(skill);}

    public int GetSkillPoints()
    { return skillPoints; }

    public void AddSkillPoint() 
    {  skillPoints++; }

    public void DeleteSkillPoint()
    { skillPoints--; }

    public static Skills[] GetSkillsEnum()
    {
        return (Skills[]) Enum.GetValues(typeof(Skills));
    }

    private void DisplayToolTip(string message, TooltipController controller)
    {
        if (controller != null)
        {
            controller.Show(message);
        }
    }

    public void SetToolTipController(TooltipController controller)
    {
        this.tooltip = controller;
    }

    public PlayerSkills.Skills GetSkillByName(string name)
    {
        if(Enum.IsDefined(typeof(Skills), name))
        {
            foreach(PlayerSkills.Skills skill in GetSkillsEnum())
            {
                if (skill.ToString() == name)
                    return skill;
            }
        }
        return PlayerSkills.Skills.None;
    }
}
