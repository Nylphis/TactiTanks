using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankParts_SC : MonoBehaviour
{
    public enum PartType {Barrel, Batteries, Breech, Frame, Radar, Radiator, RotativeStructure, TrackL, TrackR, Turret}

    public ScriptableObject partSO;
    
    [Header("Part Type")]
    public PartType partType;
    
    [Header("Mesh construction")]

    public GameObject partMesh;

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
}
