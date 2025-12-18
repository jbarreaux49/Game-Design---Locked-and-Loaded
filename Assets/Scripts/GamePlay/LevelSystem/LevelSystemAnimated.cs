using System;
using System.Collections;
using UnityEngine;

public class LevelSystemAnimated : MonoBehaviour
{
    public event EventHandler OnXPChanged;
    public event EventHandler OnLevelChanged;

    private LevelSystem levelSystem;
    private bool isAnimating;

    private int level;
    private int xp;

    public LevelSystemAnimated(LevelSystem levelSystem)
    {
        SetLevelSystem(levelSystem);
    }

    public void Setup(LevelSystem levelSystem)
    {
        this.levelSystem = levelSystem;

        level = levelSystem.GetLevel();
        xp = levelSystem.GetXP();

        levelSystem.OnXPChanged += LevelSystem_OnXpChanged;
        levelSystem.OnLevelChanged += LevelSystem_OnLevelChanged;
    }

    public void SetLevelSystem(LevelSystem levelSystem)
    {
        this.levelSystem = levelSystem;

        level = levelSystem.GetLevel();
        xp = levelSystem.GetXP();

        levelSystem.OnXPChanged += LevelSystem_OnXpChanged;
        levelSystem.OnLevelChanged += LevelSystem_OnLevelChanged;
    }

    private void LevelSystem_OnXpChanged(object sender, EventArgs e)
    {
        isAnimating = true;
        StartCoroutine(AnimateXP());
    }

    private void LevelSystem_OnLevelChanged(object sender, EventArgs e)
    {
        isAnimating = true;
        StartCoroutine(AnimateXP());
    }

    private IEnumerator AnimateXP()
    {
        while (isAnimating)
        {
            UpdateAddExperience();
            yield return null;
        }
    }

    private void UpdateAddExperience()
    {
        if (level < levelSystem.GetLevel())
        {
            AddXP();
        }
        else
        {
            if (xp < levelSystem.GetXP())
                AddXP();
            else
                isAnimating = false;
        }
    }

    public void AddXP()
    {
        xp++;
        if(xp >= levelSystem.GetXpNextLevel(level) && !levelSystem.IsMaxLevel(level))
        {
            level++;
            xp = 0;
            if (OnLevelChanged != null) OnLevelChanged(this, EventArgs.Empty);
        }
        if (OnXPChanged != null) OnXPChanged(this, EventArgs.Empty);
    }

    public int GetLevel()
    { return level; }

    public int GetXP()
    { return xp; }

    public float GetXpNormalized()
    {
        if (levelSystem.IsMaxLevel(level))
            return 1f;
        else
            return (float)xp / levelSystem.GetXpNextLevel(level);
    }

}
