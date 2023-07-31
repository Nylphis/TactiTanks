using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class DamageTank_SC : MonoBehaviour
{
    public List<GameObject> zonesTank;
    public Material damageTankMat;
    public Material tankMat;

    [Title("Zone dégâts")] [EnumToggleButtons] [OnValueChanged(nameof(Selection))]
    public ZoneTank zoneTank;

    [Title("Tiling Fissures")]
    [MinMaxSlider(-10, 10, true)] 
    public Vector2 tiling = new Vector2(-10, 10);
    
    [System.Flags]
    public enum ZoneTank
    {
        Aucun, 
        Canon = 1 << 1, 
        Chassis = 1 << 2, 
        Tourelle = 1 << 3, 
        Tourelleau = 1 << 4,
        Tous = Canon | Chassis | Tourelle | Tourelleau
    }

    public void Selection()
    {
        if (zoneTank.HasFlag(ZoneTank.Aucun))
        {
            foreach (var VARIABLE in zonesTank)
            {
                VARIABLE.GetComponent<Renderer>().material = tankMat;
            }
        }
        
        if (zoneTank.HasFlag(ZoneTank.Canon))
        {
            zonesTank[0].GetComponent<Renderer>().material = damageTankMat;
        }

        else
        {
            zonesTank[0].GetComponent<Renderer>().material = tankMat;
        }
        
        if (zoneTank.HasFlag(ZoneTank.Chassis))
        {
            zonesTank[1].GetComponent<Renderer>().material = damageTankMat;
        }

        else
        {
            zonesTank[1].GetComponent<Renderer>().material = tankMat;
        }
        
        if (zoneTank.HasFlag(ZoneTank.Tourelle))
        {
            zonesTank[2].GetComponent<Renderer>().material = damageTankMat;
        }

        else
        {
            zonesTank[2].GetComponent<Renderer>().material = tankMat;
        }
        
        if (zoneTank.HasFlag(ZoneTank.Tourelleau))
        {
            zonesTank[3].GetComponent<Renderer>().material = damageTankMat;
        }

        else
        {
            zonesTank[3].GetComponent<Renderer>().material = tankMat;
        }
        
        if (zoneTank.HasFlag(ZoneTank.Tous))
        {
            foreach (var VARIABLE in zonesTank)
            {
                VARIABLE.GetComponent<Renderer>().material = damageTankMat;
            }
        }
    }

    [Button]
    public void SetFissureValues()
    {
        damageTankMat.SetVector("_tilingFissure", tiling);
    }
}
