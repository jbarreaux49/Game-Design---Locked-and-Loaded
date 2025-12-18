using System;
using UnityEngine;

[Serializable] // ✅ Unity le reconnaît comme un objet sérialisable (PAS un composant !)
public class PlayerFlag
{
    public string flagName;
    public bool value;

    public PlayerFlag() { }

    public PlayerFlag(string name, bool val)
    {
        flagName = name;
        value = val;
    }
}
