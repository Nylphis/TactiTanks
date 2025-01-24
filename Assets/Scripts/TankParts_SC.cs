using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public interface ITankPart
{
    void ApplyTo(TankParts_SC target);
}

public class TankParts_SC : MonoBehaviour
{
    public enum PartType {Barrel, Batteries, Breech, Frame, Radar, Radiator, RotativeStructure, TrackL, TrackR, Turret}

    [SerializeField] private ScriptableObject partSO;
    
    [Header("Part Type")]
    public PartType partType;
    
    [Header("Mesh construction")]

    public GameObject partMesh = null;

    [Header("Off game")]

    public bool isAChoosablePart; //est-ce que cette partie peut-être choisie dans le garage

    [Header("In game stats")]

    public bool isTargetable;
    public float partIntegrity;
    public float armorValue;
    public float accuracyMalus;
    public float maxEnergy;

    [Header("Garage bonus")]

    public float upDamage;
    public float upRange;
    public float upAccuracy;
    public float upReloading;
    public float upGlobalIntegrity;
    public float upSpeed;
    public float upOffRoadSpeed;

    [Header("Destruction malus")]

    public float downDamage;
    public float downAccuracy;
    public float downRange;
    public float upTurretRotationSpeed;
    public float downReloading;
    public float downSpeed; // uniquement sur le déplacement, pas sur la vitesse de rotation de tourelle
    public float downOffRoadSpeed;
    public float downTurretRotationSpeed;

    [Header("Armor part")]

    public List<GameObject> armorParts;

    private void Awake()
    {
        Setup();
        InstantiatePart();
    }

    private void Setup()
    {
        if (partSO is ITankPart tankPart)
        {
            tankPart.ApplyTo(this);
            Debug.Log("Setup de la part " + partSO.name + "terminé.");
        }
        else
        {
            Debug.LogWarning("Le ScriptableObject " + partSO.name + " n'implémente pas ITankPart.");
        }
    }

    private void InstantiatePart()
    {
        Instantiate(partMesh, gameObject.transform.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);
    }

    /*
    #region MéthodeDictionnaire
    
    //DISCLAIMER : Cette méthode de fonctionnement est une alternative possible à la méthode actuelle où chaque scriptobject envoi ses propres informations.

    private Dictionary<System.Type, System.Action<ScriptableObject>> partHandlers;
    private void Awake()
    {
        partHandlers = new Dictionary<System.Type, System.Action<ScriptableObject>>
        {
            { typeof(TankPart_Barrel_SO), so => HandleBarrelSO((TankPart_Barrel_SO)so) },
            { typeof(TankPart_Batteries_SO), so => HandleBatteriesSO((TankPart_Batteries_SO)so) },
            { typeof(TankPart_Breech_SO), so => HandleBreechSO((TankPart_Breech_SO)so) },
            { typeof(TankPart_Frame_SO), so => HandleFrameSO((TankPart_Frame_SO)so) },
            { typeof(TankPart_Radar_SO), so => HandleRadarSO((TankPart_Radar_SO)so) },
            { typeof(TankPart_Radiator_SO), so => HandleRadiatorSO((TankPart_Radiator_SO)so) },
            { typeof(TankPart_RotativeStructure_SO), so => HandleRotativeStructureSO((TankPart_RotativeStructure_SO)so) },
            { typeof(TankPart_Track_SO), so => HandleTrackSO((TankPart_Track_SO)so) },
            { typeof(TankPart_Turret_SO), so => HandleTurretSO((TankPart_Turret_SO)so) }
        };
        
        Setup();
    }
    private void Setup()
    {
        if (partHandlers.TryGetValue(partSO.GetType(), out var handler))
        {
            handler.Invoke(partSO);
        }
        else
        {
            Debug.Log("Le type de ScriptableObject n'a pas de dictionnaire assigné.");
        }
    }
    private void HandleBarrelSO(TankPart_Barrel_SO so)
    {
        throw new NotImplementedException();
    }
    private void HandleBatteriesSO(TankPart_Batteries_SO so)
    {
        throw new NotImplementedException();
    }
    private void HandleBreechSO(TankPart_Breech_SO so)
    {
        throw new NotImplementedException();
    }
    private void HandleFrameSO(TankPart_Frame_SO so)
    {
        throw new NotImplementedException();
    }
    private void HandleRadarSO(TankPart_Radar_SO so)
    {
        throw new NotImplementedException();
    }
    private void HandleRadiatorSO(TankPart_Radiator_SO so)
    {
        throw new NotImplementedException();
    }
    private void HandleRotativeStructureSO(TankPart_RotativeStructure_SO so)
    {
        throw new NotImplementedException();
    }
    private void HandleTrackSO(TankPart_Track_SO so)
    {
        throw new NotImplementedException();
    }
    private void HandleTurretSO(TankPart_Turret_SO so)
    {
        throw new NotImplementedException();
    }

    #endregion
    */

}
