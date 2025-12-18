
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering;

public class DayNightCycle : MonoBehaviour
{
    [Header("Map Settings")]
    [SerializeField] private GameObject tilemapObj1;
    [SerializeField] private Gradient colorMap;
    [SerializeField] private Gradient colorDesertMap;

    [Header("Debug")]
    [SerializeField] private float maxTime = 480;
    [SerializeField] private float time = 120;
    public bool setNight;
    public bool setDay;
    private const float NIGHTTIME = 20f;
    private const float MORNINGTIME = 6f;


    private void Start()
    {
        setNight = false;
        setDay = false;
    }
    // Update is called once per frame
    void Update()
    {
        time %= maxTime;
        tilemapObj1.GetComponent<Tilemap>().color = colorMap.Evaluate((-time / maxTime) + 1f);
        //TimeDisplay on a textfield
        /*if (textObj != null)
            textObj.GetComponent<Text>().text = "Time: " + ((time % maxTime) / (maxTime / 24)).ToString("0.00");*/
        if (setNight || setDay)
        {
            if(setNight)
                time = (NIGHTTIME / 24) * maxTime;
            if (setDay)
                time = (MORNINGTIME / 24) * maxTime;
            setNight = false;
            setDay = false;
        }
        time += Time.deltaTime;
    }

    public bool IsNight()
    {
        if ((time % maxTime) / (maxTime / 24) >= NIGHTTIME || (time % maxTime) / (maxTime / 24) <= MORNINGTIME)
            return true;
        return false;
    }
}
