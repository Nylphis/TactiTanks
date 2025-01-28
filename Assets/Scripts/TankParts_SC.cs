using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.UI;

public class TankParts_SC : MonoBehaviour
{
    public enum PartType {Barrel, Batteries, Breech, Frame, Radar, Radiator, RotativeStructure, TrackL, TrackR, Turret}

    [SerializeField] private ScriptableObject partSO;
    
    [Header("Part Type")]
    public PartType partType;
    
    [Header("Mesh construction")]
    public GameObject partMesh;

    [Header("Off game")]
    public bool isAChoosablePart; //est-ce que cette partie peut-être choisie dans le garage

    [Header("In game stats")]
    public bool isTargetable;
    public bool isDestroyed;
    public float partActualIntegrity;
    public float partMaxIntegrity;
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
            tankPart.ApplyStatsTo(this);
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

    public void ReceiveDamage(float damage)
    {
        float damageDealed;
        damageDealed = (1 - (partActualIntegrity / partMaxIntegrity)) * damage;
        partActualIntegrity += damageDealed;
        Debug.Log("Dégats subit : " + damageDealed + "Intégrité restante : " + partActualIntegrity);
        IsPartDestroyed();
    }

    public void IsPartDestroyed()
    {
        if (partActualIntegrity <= 0f)
        {
            isDestroyed = true;
        }
        else
        {
            return;
        }
    }
}
