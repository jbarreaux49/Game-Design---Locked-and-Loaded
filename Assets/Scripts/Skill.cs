using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Skill : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    [SerializeField] private string name;
    [SerializeField] private string displayName;
    [SerializeField] private string description;
    [SerializeField] private GameObject tooltipPrefab;
    [SerializeField] private GameObject player;
    private GameObject tooltip;

    public TooltipController ToolTipContoller(PlayerSkills.Skills skill)
    {
        PlayerSkills playerSkills = player.GetComponent<PlayerController>().GetPlayerSkills();
        if (!playerSkills.CanUnlock(skill) || playerSkills.GetSkillPoints() < 1)
        {
            tooltip = Instantiate(tooltipPrefab, transform);
            tooltip.GetComponent<RectTransform>().position = (Input.mousePosition - new Vector3(0, 100, 0));
            tooltip.transform.SetAsLastSibling();
            TooltipController controller = tooltip.GetComponent<TooltipController>();
            Destroy(tooltip, .5f);
            return controller;
        }
        return null;
    }

    public void ChangeImageBackground()
    {
        this.GetComponent<Image>().color = Color.white;
    }

    private bool IsActive() {
        return GetComponent<Image>().color == Color.white;
    }

    public string GetName()
    { return name; }

    public void OnPointerEnter(PointerEventData eventData) {
        tooltip = Instantiate(tooltipPrefab, this.transform.parent.parent.parent);
        tooltip.transform.SetAsLastSibling();
        TooltipController controller = tooltip.GetComponent<TooltipController>();
        controller.Show(displayName, IsActive() ? description + "  [UNLOCKED]" : description + "  [COST: 1SP]");
    }

    public void OnPointerExit(PointerEventData eventData) {
        Destroy(tooltip);
    }

}
