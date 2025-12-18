using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KeybindController : MonoBehaviour {
    [SerializeField] private TMP_Text key;
    [SerializeField] private TMP_Text desc;

    public void Create(string name, string description) {
        key.text = name;
        desc.text = description;
    }

    public string GetKey()
    { return key.text; }

    public string GetDesc()
    { return desc.text; }
}
