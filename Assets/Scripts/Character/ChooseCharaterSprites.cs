using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChooseCharaterSprites : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private List<Sprite> walkDownSpritesPrisoner;
    [SerializeField] private List<Sprite> walkUpSpritesPrisoner;
    [SerializeField] private List<Sprite> walkRightSpritesPrisoner;
    [SerializeField] private List<Sprite> walkLeftSpritesPrisoner;

    [SerializeField] private List<Sprite> walkDownSpritesNormalGuyBlack;
    [SerializeField] private List<Sprite> walkUpSpritesNormalGuyBlack;
    [SerializeField] private List<Sprite> walkRightSpritesNormalGuyBlack;
    [SerializeField] private List<Sprite> walkLeftSpritesNormalGuyBlack;

    [SerializeField] private List<Sprite> walkDownSpritesNormalGuy;
    [SerializeField] private List<Sprite> walkUpSpritesNormalGuy;
    [SerializeField] private List<Sprite> walkRightSpritesNormalGuy;
    [SerializeField] private List<Sprite> walkLeftSpritesNormalGuy;

    [SerializeField] private List<Sprite> walkDownSpritesNormalGirl;
    [SerializeField] private List<Sprite> walkUpSpritesNormalGirl;
    [SerializeField] private List<Sprite> walkRightSpritesNormalGirl;
    [SerializeField] private List<Sprite> walkLeftSpritesNormalGirl;

    [SerializeField] private List<Sprite> walkDownSpritesAngryGuy;
    [SerializeField] private List<Sprite> walkUpSpritesAngryGuy;
    [SerializeField] private List<Sprite> walkRightSpritesAngryGuy;
    [SerializeField] private List<Sprite> walkLeftSpritesAngryGuy;

    [SerializeField] private List<Sprite> walkDownSpritesGrandpa;
    [SerializeField] private List<Sprite> walkUpSpritesGrandpa;
    [SerializeField] private List<Sprite> walkRightSpritesGrandpa;
    [SerializeField] private List<Sprite> walkLeftSpritesGrandpa;

    [SerializeField] private List<Sprite> walkDownSpritesGrandma;
    [SerializeField] private List<Sprite> walkUpSpritesGrandma;
    [SerializeField] private List<Sprite> walkRightSpritesGrandma;
    [SerializeField] private List<Sprite> walkLeftSpritesGrandma;

    [SerializeField] private int chosenCharacter;


    private void Awake()
    {
        SetCharacter(GameInfo.Character);
    }

    public List<Sprite>[] GetSprites()
    {
        List<Sprite>[] spriteLists = new List<Sprite>[3];
        switch (chosenCharacter) {
            case 0:
                return new List<Sprite>[]
                {
                    walkDownSpritesPrisoner,
                    walkUpSpritesPrisoner,
                    walkRightSpritesPrisoner,
                    walkLeftSpritesPrisoner
                };
            case 1:
                return new List<Sprite>[]
                {
                        walkDownSpritesNormalGuyBlack,
                        walkUpSpritesNormalGuyBlack,
                        walkRightSpritesNormalGuyBlack,
                        walkLeftSpritesNormalGuyBlack
                };
            case 2:
                return new List<Sprite>[]
                {
                        walkDownSpritesNormalGuy,
                        walkUpSpritesNormalGuy,
                        walkRightSpritesNormalGuy,
                        walkLeftSpritesNormalGuy
                };
            case 3:
                return new List<Sprite>[]
                {
                        walkDownSpritesNormalGirl,
                        walkUpSpritesNormalGirl,
                        walkRightSpritesNormalGirl,
                        walkLeftSpritesNormalGirl
                };
            case 4:
                return new List<Sprite>[]
                {
                        walkDownSpritesAngryGuy,
                        walkUpSpritesAngryGuy,
                        walkRightSpritesAngryGuy,
                        walkLeftSpritesAngryGuy
        };
            case 5:
                return new List<Sprite>[]
                {
                        walkDownSpritesGrandpa,
                        walkUpSpritesGrandpa,
                        walkRightSpritesGrandpa,
                        walkLeftSpritesGrandpa
                };
            case 6:
                return new List<Sprite>[]
                {
                        walkDownSpritesGrandma,
                        walkUpSpritesGrandma,
                        walkRightSpritesGrandma,
                        walkLeftSpritesGrandma
                };
            default:
                return new List<Sprite>[]
                {
                        walkDownSpritesPrisoner,
                        walkUpSpritesPrisoner,
                        walkRightSpritesPrisoner,
                        walkLeftSpritesPrisoner
                };
        }
    }

    public void SetCharacter(int value)
    { this.chosenCharacter = Mathf.Clamp(value,0,6); } 
}
