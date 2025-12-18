using UnityEngine;
using System;
using TMPro;

public class GameDebugger : Debugger
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private MenuController menuController;
    //[SerializeField] private DayNightCycle dayNightCycle;

    public void TakeDamage(float amount)
    {
        playerController.Damage(amount); 
        if(playerController.Health < 0) playerController.Health = 0;
    }

    public void Heal(float amount)
    {
        if (playerController.Health + amount <= 100) playerController.Heal(amount);
    }

    public void AddXP(int amount) {
        playerController.AddXP(amount);
    }

    public void UnlockSkill()
    {
        string text = GameObject.Find("DropdownSkill").GetComponent<TMP_Dropdown>().captionText.text;
        PlayerSkills skills = playerController.GetPlayerSkills();
        foreach(PlayerSkills.Skills skill in PlayerSkills.GetSkillsEnum())
        {
            if(skill.ToString()  == text)
            {
                skills.AddSkillPoint();
                if(!skills.TryUnlockSkill(skill))
                    skills.DeleteSkillPoint();
            }
        }
    }
}
