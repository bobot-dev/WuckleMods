using System.Collections.Generic;
using UnityEngine;

namespace BobotQOL.InputStuff;

public class HoldInputCooldown : MonoBehaviour
{
    public static Dictionary<HandItem, HoldInputCooldown> cooldownControllers = new Dictionary<HandItem, HoldInputCooldown>();

    public float cooldown;
    public bool held;
    public HandItem item;
    
    void OnEnable()
    {
        held = false;
    }

    void Update()
    {
        cooldown -= Time.deltaTime;
    }

    void OnDestroy()
    {
        cooldownControllers.Remove(item);
    }
}
