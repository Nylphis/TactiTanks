using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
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
    [Range(0, 100)] public float maxRange = 20f;
    [Range(0, 100)] public float tankAccuracy = 5f;
    [Range(0, 100)] public float inaccuracy = 2f;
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





[Serializable]
public class Armor
{
    public float intergrity;
    public float damageReduction;
    public GameObject plating;
}





public class TankStats_SC : MonoBehaviour
{
    #region Variables

    public Tank tank;

    [Header("Parts")]
    [SerializeField] private TankParts_SC barrelPart;
    [SerializeField] private TankParts_SC batteriesPart;
    [SerializeField] private TankParts_SC breechPart;
    [SerializeField] private TankParts_SC framePart;
    [SerializeField] private TankParts_SC radarPart;
    [SerializeField] private TankParts_SC radiatorPart;
    [SerializeField] private TankParts_SC rotativeStructurePart;
    [SerializeField] private TankParts_SC trackLPart;
    [SerializeField] private TankParts_SC trackRPart;
    [SerializeField] private TankParts_SC turretPart;

    #endregion
    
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

        tank.tankName = gameObject.name; // définie le nom du tank comme étant le nom du gameObject
    }

    private void Start() // doit se lancer après l'awake des "TankParts_SC" mais avant le start de "TankMouvement_SC"
    {
        SearchForParts();
        GetPartObject();
        SendStats();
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
    private void SearchForParts()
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

    // parcours la liste des parties du tank dans la classe "Tank", récupère chaque partie et lui assigne un GameObject (de cette façon on peut de façon plus rapide acdèder à une partie spécifique)
    private void GetPartObject()
    {
        foreach (var tankParts in tank.Parts)
        {
            TankParts_SC tankParts_SC = tankParts.GetComponent<TankParts_SC>();
            switch (tankParts_SC.partType)
            {
                case(TankParts_SC.PartType.Barrel):
                {
                    barrelPart = tankParts_SC;
                    break;
                }
                case(TankParts_SC.PartType.Batteries):
                {
                    batteriesPart = tankParts_SC;
                    break;
                }
                case(TankParts_SC.PartType.Breech):
                {
                    breechPart = tankParts_SC;
                    break;
                }
                case(TankParts_SC.PartType.Frame):
                {
                    framePart = tankParts_SC;
                    break;
                }
                case(TankParts_SC.PartType.Radar):
                {
                    radarPart = tankParts_SC;
                    break;
                }
                case(TankParts_SC.PartType.Radiator):
                {
                    radiatorPart = tankParts_SC;
                    break;
                }
                case(TankParts_SC.PartType.RotativeStructure):
                {
                    rotativeStructurePart = tankParts_SC;
                    break;
                }
                case(TankParts_SC.PartType.TrackL):
                {
                    trackLPart = tankParts_SC;
                    break;
                }
                case(TankParts_SC.PartType.TrackR):
                {
                    trackRPart = tankParts_SC;
                    break;
                }
                case(TankParts_SC.PartType.Turret):
                {
                    turretPart = tankParts_SC;
                    break;
                }
                default:Debug.Log("Partie invalide");
                    break;
            }
        }
    }
    
    // récupére, combine et envoie les stats de chaques parties du tank dans la classe "Tank"
    [Button]
    public void SendStats()
    {
        //combine et envoie les stats des parties
        tank.rawDamage = (barrelPart.upDamage) - (barrelPart.DownDamage);
        tank.maxIntegrity = (tank.baseIntegrity + framePart.upGlobalIntegrity + trackLPart.upGlobalIntegrity + trackRPart.upGlobalIntegrity + turretPart.upGlobalIntegrity);
        tank.maxRange = (barrelPart.upRange + radarPart.upRange) - (radarPart.DownRange);
        tank.tankAccuracy = (barrelPart.upAccuracy + breechPart.upAccuracy + radarPart.upAccuracy + turretPart.upAccuracy) - (barrelPart.DownAccuracy + radarPart.DownAccuracy);
        tank.reloadTime = (barrelPart.upReloading + breechPart.upReloading) - (breechPart.DownReloading);
        tank.turretSpeed = (breechPart.upTurretRotationSpeed + turretPart.upTurretRotationSpeed) - (rotativeStructurePart.DownTurretRotationSpeed);
        tank.offRoad = (trackLPart.upOffRoadSpeed + trackRPart.upOffRoadSpeed + radiatorPart.upOffRoadSpeed) - (radiatorPart.DownOffRoadSpeed);
        tank.speed = (framePart.upSpeed + trackLPart.upSpeed + trackRPart.upSpeed + radiatorPart.upSpeed) - (trackLPart.DownSpeed + trackRPart.DownSpeed + radiatorPart.DownSpeed);
        tank.maxEnergy = (batteriesPart.maxEnergy);

        //envoi l'intégrité des parties
        tank.barrelIntegrity = (barrelPart.partActualIntegrity);
        tank.batteriesIntegrity = (batteriesPart.partActualIntegrity);
        tank.breechIntegrity = (breechPart.partActualIntegrity);
        tank.radarIntegrity = (radarPart.partActualIntegrity);
        tank.radiatorIntegrity = (radiatorPart.partActualIntegrity);
        tank.rotativeStructureIntegrity = (rotativeStructurePart.partActualIntegrity);
        tank.trackLIntegrity = (trackLPart.partActualIntegrity); 
        tank.trackRIntegrity = (trackRPart.partActualIntegrity);

        //envoi la valeur de blindage des parties et des plaques de blindage
        tank.plateBarrelIntegrity = (barrelPart.armorValue);
        tank.plateFrameFront = (framePart.armorValue);
        tank.plateFrameBack = (framePart.armorValue);
        tank.plateFrameLeft = (framePart.armorValue);
        tank.plateFrameRight = (framePart.armorValue);
        tank.plateTrackLIntegrity = (trackLPart.armorValue);
        tank.plateTrackRIntegrity = (trackRPart.armorValue);
        tank.plateTurretIntegrity = (turretPart.armorValue);
    }
    
    public void UpdateStats() //identique à "SendStats" mais ne tranmets pas certaines valeur comme l'intégrité ou l'énergie (pour éviter de reset ces valeurs)
    {
        //combine et envoie les stats des parties
        tank.rawDamage = (barrelPart.upDamage) - (barrelPart.DownDamage);
        tank.maxRange = (barrelPart.upRange + radarPart.upRange) - (radarPart.DownRange);
        tank.tankAccuracy = (barrelPart.upAccuracy + breechPart.upAccuracy + radarPart.upAccuracy + turretPart.upAccuracy) - (barrelPart.DownAccuracy + radarPart.DownAccuracy);
        tank.reloadTime = (barrelPart.upReloading + breechPart.upReloading) - (breechPart.DownReloading);
        tank.turretSpeed = (breechPart.upTurretRotationSpeed + turretPart.upTurretRotationSpeed) - (rotativeStructurePart.DownTurretRotationSpeed);
        tank.offRoad = (trackLPart.upOffRoadSpeed + trackRPart.upOffRoadSpeed + radiatorPart.upOffRoadSpeed) - (radiatorPart.DownOffRoadSpeed);
        tank.speed = (framePart.upSpeed + trackLPart.upSpeed + trackRPart.upSpeed + radiatorPart.upSpeed) - (trackLPart.DownSpeed + trackRPart.DownSpeed + radiatorPart.DownSpeed);

        //envoi l'intégrité des parties
        tank.barrelIntegrity = (barrelPart.partActualIntegrity);
        tank.batteriesIntegrity = (batteriesPart.partActualIntegrity);
        tank.breechIntegrity = (breechPart.partActualIntegrity);
        tank.radarIntegrity = (radarPart.partActualIntegrity);
        tank.radiatorIntegrity = (radiatorPart.partActualIntegrity);
        tank.rotativeStructureIntegrity = (rotativeStructurePart.partActualIntegrity);
        tank.trackLIntegrity = (trackLPart.partActualIntegrity); 
        tank.trackRIntegrity = (trackRPart.partActualIntegrity);

        //envoi la valeur de blindage des parties et des plaques de blindage
        tank.plateBarrelIntegrity = (barrelPart.armorValue);
        tank.plateFrameFront = (framePart.armorValue);
        tank.plateFrameBack = (framePart.armorValue);
        tank.plateFrameLeft = (framePart.armorValue);
        tank.plateFrameRight = (framePart.armorValue);
        tank.plateTrackLIntegrity = (trackLPart.armorValue);
        tank.plateTrackRIntegrity = (trackRPart.armorValue);
        tank.plateTurretIntegrity = (turretPart.armorValue);
    }

    public void ReceiveDamage(float damageReceived)
    {
        tank.maxIntegrity -= damageReceived;
        Debug.Log("Dégats au tank : " + damageReceived);
        Debug.Log("Intégrité du tank restante : " + tank.maxIntegrity);
        if (tank.maxIntegrity <= 0)
        {
            Debug.Log(tank.tankName + " est détruit !");
        }
    }
    
    [Button]
    private void RefillEnergy()
    {
        tank.energyLeft = tank.maxEnergy;
    }

    [Button]
    private void UpIntegrity()
    {
        tank.maxIntegrity += 10f;
        Debug.Log("Intégrité du tank restante : " + tank.maxIntegrity);
    }
    
    [Button]
    private void DownIntegrity()
    {
        tank.maxIntegrity -= 10f;
        Debug.Log("Intégrité du tank restante : " + tank.maxIntegrity);
    }
    
    public void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(gameObject.transform.position, tank.maxRange);
    }
}
