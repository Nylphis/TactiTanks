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
    public List<GameObject> alliedTanks = new List<GameObject>();
    public List<GameObject> enemyTanks = new List<GameObject>();

    [Header("General")]
    [Range(0, 200)] public float maxEnergy;
    [Range(0, 200)] public float energyLeft;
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
    
    public Tank tank;

    private void Awake()
    {
        if(gameObject.CompareTag("BlueTeam"))
        {
            tank.alliedTag = "BlueTeam";
            tank.enemyTag = "RedTeam";
        }

        if (gameObject.CompareTag("RedTeam"))
        {
            tank.alliedTag = "RedTeam";
            tank.enemyTag = "BlueTeam";
        }
        DefineAlly();
        DefineEnemy();
        RefillEnergy();
    }
    
    private void DefineAlly()
    {
        GameObject[] ally = GameObject.FindGameObjectsWithTag(tank.alliedTag);

        foreach (GameObject allyObj in ally)
        {
            tank.alliedTanks.Add(allyObj);
        }
    }

    private void DefineEnemy()
    {
        GameObject[] enemy = GameObject.FindGameObjectsWithTag(tank.enemyTag);

        foreach(GameObject enemyObj in enemy)
        {
            tank.enemyTanks.Add(enemyObj);
        }
    }

    //récupère les gameObjects en enfant des objets nommés "TankParts" et "ArmorParts" et les stock dans les list "Parts" et "Plate" de la class "Tank"
    public void SearchForParts()
    {
        Transform tankParts = gameObject.transform.Find("TankParts");
        Transform armorParts = gameObject.transform.Find("ArmorParts");
        
        int partsCount = tankParts.childCount;

        for (int i = 0; i < partsCount; i++)
        {
            Transform child = tankParts.GetChild(i);
            tank.Parts.Add(child.gameObject);
        }
        
        int plateCount = armorParts.childCount;

        for (int i = 0; i < plateCount; i++)
        {
            Transform child = armorParts.GetChild(i);
            tank.Plate.Add(child.gameObject);
        }
    }
    
    [Button]
    void RefillEnergy()
    {
        tank.energyLeft = tank.maxEnergy;
    }
}
