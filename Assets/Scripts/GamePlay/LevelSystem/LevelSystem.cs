using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;

public class LevelSystem
{
    public event EventHandler OnLevelChanged;
    public event EventHandler OnXPChanged;

    public class OnLevelChangedArgs : EventArgs
    {
        int current_level;
        int next_level;

        public OnLevelChangedArgs(int current_level, int next_level)
        {
            this.current_level = current_level;
            this.next_level = next_level;
        }

        public int CurrentLevel
        {
            get { return current_level; }
            set { this.current_level = value; }
        }
        public int NextLevel
        {
            get { return next_level; }
            set { this.next_level = value; }
        }
    }

    public class OnXPChangedArgs : EventArgs
    {
        int current_xp;
        int next_xp;

        public OnXPChangedArgs(int current_level, int next_level)
        {
            this.current_xp = current_level;
            this.next_xp = next_level;
        }

        public int CurrentLevel
        {
            get { return current_xp; }
            set { this.current_xp = value; }
        }
        public int NextLevel
        {
            get { return next_xp; }
            set { this.next_xp = value; }
        }
    }

    [SerializeField] private int level;
    [SerializeField] private int xp;

    private static readonly int[] xpPerLevel = new[] { 100, 120, 140, 160, 180 }; 

    // Start is called before the first frame update
    public LevelSystem()
    {
        level = 0;
        xp = 0;
    }

    public void AddXP(int amount)
    {
        if (!IsMaxLevel())
        {
            int old_xp = xp;
            xp += amount;
            while (!IsMaxLevel() && xp >= GetXpNextLevel(level))
            {
                xp -= GetXpNextLevel(level);
                level++;
                OnLevelChangedArgs arg = new OnLevelChangedArgs(level-1, level);
                if (OnLevelChanged != null) OnLevelChanged(this, arg);
            }
            if (OnXPChanged != null) OnXPChanged(this, new OnXPChangedArgs(old_xp, xp));
        }
    }

    public int GetLevel()
    { return level; }
    public int GetXP()
    { return xp; }
    public float GetXpNormalized()
    {
        if (IsMaxLevel())
            return 1f;
        else
            return xp / GetXpNextLevel(level);  
    }
    public int GetXpNextLevel(int level)
    {
        if (level < xpPerLevel.Length)
            return xpPerLevel[level];
        else
        {
            Debug.LogError("Level invalid: " + level);
            return -1;
        }
    }
    public bool IsMaxLevel()
    { return IsMaxLevel(level); }
    public bool IsMaxLevel(int level)
    { return level == xpPerLevel.Length - 1; }
}
