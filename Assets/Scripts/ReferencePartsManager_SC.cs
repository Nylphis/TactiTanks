using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReferencePartsManager_SC : MonoBehaviour
{
    /*
    [Header("Script Reference")]
    public PartsManager_SC partsManager_SC;
    */

    [Header("Part Type")]
    public PartType partType;
    public enum PartType {Barrel, Batteries, Breech, Frame, Radar, Radiator, RotativeStructure, TrackL, TrackR, Turret}

    //public ScriptableObject part;

    /*
    private void Awake()
    {
        partsManager_SC = GetComponentInParent<PartsManager_SC>();

        switch (partType)
        {
            case PartType.Barrel:
                {
                    CopieBarrel();
                    break;
                }
            case PartType.Batteries:
                {
                    CopieBatteries(); 
                    break;
                }
            case PartType.Breech:
                {
                    CopieBreech();
                    break;
                }
            case PartType.Frame:
                {
                    CopieFrame();
                    break;
                }
            case PartType.Radar:
                {
                    CopieRadar();
                    break;
                }
            case PartType.Radiator:
                {
                    CopieRadiator();
                    break;
                }
            case PartType.RotativeStructure:
                {
                    CopieRotativeStructure();
                    break;
                }
            case PartType.TrackL:
                {
                    CopieTrack();
                    break;
                }
            case PartType.TrackR:
                {
                    CopieTrack();
                    break;
                }
            case PartType.Turret:
                {
                    CopieTurret();
                    break;
                }
        }
        
    }

    private void CopieBarrel()
    {

    }
    private void CopieBatteries()
    {
        
    }
    private void CopieBreech()
    {
        
    }
    private void CopieFrame()
    {
        
    }
    private void CopieRadar()
    {
        
    }
    private void CopieRadiator()
    {
        
    }
    private void CopieRotativeStructure()
    {
        
    }
    private void CopieTrack()
    {
        
    }
    private void CopieTurret()
    {
        
    }
    */
}
