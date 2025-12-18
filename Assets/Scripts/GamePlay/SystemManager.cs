using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SystemManager : MonoBehaviour
{
    [SerializeField] private PlayerController playercontroller;
    private LevelSystem levelSystem;
    private LevelSystemAnimated levelSystemAnimated;
    [SerializeField] private MenuController menuController;

    private void Awake()
    {
        levelSystem = new LevelSystem();
        levelSystemAnimated = this.GetComponent<LevelSystemAnimated>();
        levelSystemAnimated.Setup(levelSystem);

        playercontroller.SetLevelSystem(levelSystem);

        menuController.SetLevelSystem(levelSystemAnimated);
    }
}
