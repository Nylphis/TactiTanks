using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[System.Serializable]
public class Tank
{
    public enum tankType { light, medium, heavy}
    public string tankName;
    public tankType type;
    public List<GameObject> Parts = new List<GameObject>(); //Liste de toutes les parties visables du tank
    public List<GameObject> Plate = new List<GameObject>(); //Liste de toutes les parties de blindage du tank

    [Header("Squad")]
    public string alliedTag;
    public string enemyTag;

    [Header("General")]
    [Range(0, 200)] public float maxEnergy;
    [Range(0, 200)] public float baseIntegrity;
    public float maxIntegrity;


    [Header("Movement")]
    [Range(0, 200)] public float speed;
    [Range(0, 50)] public float offRoad;

    [Header("Shoot")]
    [Range(0, 50)] public float maxRange = 20f;
    [Range(0, 50)] public float tankAccuracy = 5f;
    [Range(0, 50)] public float inaccuracy = 2f;
    public AnimationCurve barrelAccuracy;
    [Range(0, 300)] public float turretSpeed;
    [Range(0, 300)] public float reloadTime;

    [Header("Damage")]
    [Range(0, 200)] public float rawDamage;
    public Armor[] defense;

    [Header("Parts Integrity")] 
    public float barrelIntegrity;
    public float batteriesIntegrity;
    public float breechIntegrity;
    public float radarIntegrity;
    public float radiatorIntegrity;
    public float rotativeStructureIntegrity;
    public float trackLIntegrity;
    public float trackRIntegrity;
    
    [Header("Plates Integrity")]
    public float plateBarrelIntegrity;
    public float plateTrackLIntegrity;
    public float plateTrackRIntegrity;
    public float plateTurretIntegrity;
    public float plateFrameFront;
    public float plateFrameBack;
    public float plateFrameLeft;
    public float plateFrameRight;
}

[System.Serializable]
public class Armor
{
    public float intergrity;
    public float damageReduction;
    public GameObject plating;
}
public class TankStats_SC : MonoBehaviour
{
    private float energyMax = 50;
    public float energyLeft;
    public Tank tankStat;

    private void Awake()
    {
        if(gameObject.tag == "BlueTeam")
        {
            tankStat.alliedTag = "BlueTeam";
            tankStat.enemyTag = "RedTeam";
        }

        if (gameObject.tag == "RedTeam")
        {
            tankStat.alliedTag = "RedTeam";
            tankStat.enemyTag = "BlueTeam";
        }
        RefillEnergy();
    }

    //récupère tous les enfants de l'enfant à l'indice 0 pour les mettres dans la liste "Parts"
    public void SearchForParts()
    {
        int partsCount = transform.GetChild(1).childCount;

        for (int i = 0; i < partsCount; i++)
        {
            Transform child = transform.GetChild(1).GetChild(i);
            tankStat.Parts.Add(child.gameObject);
        }
        
        int plateCount = transform.GetChild(2).childCount;

        for (int i = 0; i < plateCount; i++)
        {
            Transform child = transform.GetChild(1).GetChild(i);
            tankStat.Plate.Add(child.gameObject);
        }
    }
    
    
    [Button]
    void RefillEnergy()
    {
        energyLeft = energyMax;
    }
}
