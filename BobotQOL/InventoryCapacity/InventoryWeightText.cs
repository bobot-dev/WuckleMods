using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace BobotQOL;

public class InventoryWeightText : MonoBehaviour
{
    public Inventory inventory;
    public TextMeshPro textMeshPro;

    float lastWeight;
    float lastCapacity;


    void Update()
    {
        float weight = inventory.GetInventoryWeight();
        float capacity = inventory.GetUnencumberanceAmount() + 1;

        if (Mathf.Approximately(lastWeight, weight) && Mathf.Approximately(lastCapacity, capacity))
            return;
        

        var colour = inventory.bagHandler.backgroundCircle.color;
        
        string weightString = weight.ToString(CultureInfo.InvariantCulture);
        string capacityString = capacity.ToString(CultureInfo.InvariantCulture);
        
        var padding = Mathf.Max(weightString.Length, capacityString.Length, 0);
        string gap = new(' ', Mathf.Max(4 - padding, 0));
        
        weightString = weightString.PadLeft(padding, '0');
        capacityString = capacityString.PadLeft(padding, '0');

        textMeshPro.text = $"<sprite name=\"controller/mouse/left_button\"> - LEFT HAND{gap}[<color=#{ColorUtility.ToHtmlStringRGB(colour)}>{weightString} / {capacityString}</color>]{gap}RIGHT HAND - <sprite name=\"controller/mouse/right_button\">";

        lastWeight = weight;
        lastCapacity = capacity;
    }
}
