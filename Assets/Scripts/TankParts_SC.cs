using System.Collections.Generic;
using UnityEngine;

public class TankParts_SC : MonoBehaviour
{
    #region Variables
    
    public enum PartType {Barrel, Batteries, Breech, Frame, Radar, Radiator, RotativeStructure, TrackL, TrackR, Turret}

    [SerializeField] private ScriptableObject partSO;
    private TankStats_SC tankStats_SC;
    private ObstacleValue_SC obstacleValue_SC;
    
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
    public float upTurretRotationSpeed;

    [Header("Destruction malus")]
    public float downDamage;
    public float downAccuracy;
    public float downRange;
    public float downReloading;
    public float downSpeed; // uniquement sur le déplacement, pas sur la vitesse de rotation de tourelle
    public float downOffRoadSpeed;
    public float downTurretRotationSpeed;

    [Header("Armor part")]
    public List<GameObject> armorParts;

    #endregion
    private void Awake()
    {
        Setup();
        InstantiatePart();
        tankStats_SC = GetComponentInParent<TankStats_SC>();
        obstacleValue_SC = GetComponentInChildren<ObstacleValue_SC>();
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

    public void ReceiveDamage(float damageReceived)
    {
        float damageToTank;
        damageToTank = (1 - (partActualIntegrity / partMaxIntegrity)) * damageReceived; // retourne toujours 0 si la partie a 100% d'intégrité, ce qui fait que l'intégrité du tank ne baisse pas tant que la partie n'a pas pris de dégâts
        
        partActualIntegrity -= damageReceived;
        Debug.Log(gameObject.name + " a subit : " + damageReceived + " dégats.");
        Debug.Log("Intégrité de la partie restante : " + partActualIntegrity);
        IsPartDestroyed();
        
        tankStats_SC.ReceiveDamage(damageToTank); //la logique est faite plus haut pour garantir une annulation de coup
        tankStats_SC.UpdateStats();
    }

    public void IsPartDestroyed()
    {
        if (partActualIntegrity <= 0f)
        {
            Debug.Log("La partie " + partSO.name + " est détruite.");
            isDestroyed = true;
            isTargetable = false;
            obstacleValue_SC.obstacleValue = 0f;
            partActualIntegrity = 0f; //remet sa valeur à 0 au cas où elle soit en négatif
        }
    }

    //Les variables de la région si dessous sont à appeler au lieu des variables de la partie "Destruction malus" au dessus car elles s'adaptent en foncion du booléen "isDestroyed"
    #region Modification après destruction
    public float DownDamage 
    { 
        get { return isDestroyed ? downDamage : 0f; } //si isDestroyed est faux, downDamage prend la valeur de 0
        set { downDamage = value; } // sinon downDamage reprend sa valeur réelle
    }
    public float DownAccuracy 
    { 
        get { return isDestroyed ? downAccuracy : 0f; }
        set { downAccuracy = value; }
    }
    public float DownRange 
    { 
        get { return isDestroyed ? downRange : 0f; }
        set { downRange = value; }
    }
    public float DownReloading 
    { 
        get { return isDestroyed ? downReloading : 0f; }
        set { downReloading = value; }
    }
    public float DownSpeed 
    { 
        get { return isDestroyed ? downSpeed : 0f; }
        set { downSpeed = value; }
    }
    public float DownOffRoadSpeed 
    { 
        get { return isDestroyed ? downOffRoadSpeed : 0f; }
        set { downOffRoadSpeed = value; }
    }
    public float DownTurretRotationSpeed 
    { 
        get { return isDestroyed ? downTurretRotationSpeed : 0f; }
        set { downTurretRotationSpeed = value; }
    }
    
    #endregion
}
