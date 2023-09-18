using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static ReferencePartsManager_SC;

public class ScopeAndShoot_SC : MonoBehaviour
{
    #region Variables
    [Header("Script références")]
    [HideInInspector] public FindEnemyTank_SC findEnemyTank_SC;
    [HideInInspector] public TankStats_SC tankStats_SC;
    public List<GameObject> alliedTanks = new List<GameObject>();
    [HideInInspector] public string _alliedTag;

    [Header("Paramètres de tir")]
    [HideInInspector] public float _maxRange;
    [HideInInspector] public float _tankAccuracy;
    [HideInInspector] public float _inaccuracy;
    [HideInInspector] public AnimationCurve _barrelAccuracy;
    
    [Header("Paramètres de ciblage")]
    [SerializeField] private List<GameObject> partsInRange = new List<GameObject>();
    [SerializeField] private List<GameObject> touchedObstacles = new List<GameObject>();

    [SerializeField] private List<GameObject> poolOfTargetedTanks = new List<GameObject>();
    [SerializeField] private List<GameObject> poolOfTargetedParts = new List<GameObject>();

    [Header("Information sur la cible")]
    public GameObject targetedTank;
    public GameObject targetedPart;
    public float distanceToPart;
    public float obstacleValue;
    public float accuracyFalloff;
    public float generalAccuracy;
    public float missChance;
    public float globalMiss = 0f;
    public float localMiss = 0f;
    public float scratchChance = 0f;

    [Header("Application des dégâts")]
    public float targetedPartMaxIntegrity;
    public float targetedPartActualIntegrity;
    public float tankRawDamage;
    public float damageDealed;

    private int targetIndex = 0;
    private int partIndex = 0;

    #endregion

    private void Awake()
    {
        Setup();
    }

    public void Setup()
    {
        tankStats_SC = gameObject.GetComponentInParent<TankStats_SC>();
        findEnemyTank_SC = gameObject.GetComponent<FindEnemyTank_SC>();
        _alliedTag = tankStats_SC.tankStat.alliedTag;
        _maxRange = tankStats_SC.tankStat.maxRange;
        _tankAccuracy = tankStats_SC.tankStat.tankAccuracy;
        _inaccuracy = tankStats_SC.tankStat.inaccuracy;
        _barrelAccuracy = tankStats_SC.tankStat.barrelAccuracy;

        GameObject[] enemy = GameObject.FindGameObjectsWithTag(_alliedTag);

        foreach (GameObject enemyObj in enemy)
        {
            alliedTanks.Add(enemyObj);
        }
    }

    #region Choosing target

    //met dans une liste les ennemis
    public void SetTargetsPool()
    {
        poolOfTargetedTanks = findEnemyTank_SC.validTarget;
    }

    [Button(ButtonSizes.Large)]
    public void ChooseTarget()
    {
        NextTarget(1);
    }
    public void NextTarget(int indexUp)
    {
        targetIndex = (targetIndex + indexUp + poolOfTargetedTanks.Count) % poolOfTargetedTanks.Count;
        targetedTank = poolOfTargetedTanks[targetIndex];
        poolOfTargetedParts = new List<GameObject>(targetedTank.GetComponent<TankStats_SC>().tankStat.Parts);
        partIndex = 0;
        NextTankPart(0);
    }

    [Button(ButtonSizes.Large)]
    public void ChoosePartToShoot()
    {
        NextTankPart(1);
    }

    public void NextTankPart(int indexUp)
    {
        partIndex = (partIndex + indexUp + poolOfTargetedParts.Count) % poolOfTargetedParts.Count;
        targetedPart = poolOfTargetedParts[partIndex];
    }

    #endregion

    #region Scope region
    [Button(ButtonSizes.Large)]
    public void ScopeOnPart()
    {
        float _distanceToPart = Vector3.Distance(targetedPart.transform.position, transform.position);
        distanceToPart = _distanceToPart;
        

        IsThereObstacles();
        FDP();
        FinalAccuracy();
        ScopedPartInfo();
    }

    //check si il y a un obstacle entre le point de tir et la partie visée, puis stock le/les obstacles dans une liste
    public void IsThereObstacles()
    {
        touchedObstacles.Clear();
        RaycastHit[] hits = Physics.RaycastAll(transform.position, targetedPart.transform.position - transform.position, distanceToPart);

        // Vérifie s'il y a des collisions
        if (hits.Length > 0)
        {
            // Parcourt tous les rayons touchés
            foreach (RaycastHit hit in hits)
            {
                GameObject hitObject = hit.collider.gameObject;
                // Ajoute les objets trouvés dans une liste
                touchedObstacles.Add(hitObject);
            }
            //retire du pool des obstacles l'objet visé pour ne prendre que les objets sur le chemin
            touchedObstacles.Remove(targetedPart);
        }

        ObstacleValue();
    }

    //calcul le montant total du bloquage entre le point de tir et la partie visée
    public void ObstacleValue()
    {
        obstacleValue = 0f;

        if(touchedObstacles != null)
        {
            foreach (GameObject touchedObstacle in touchedObstacles)
            {
                obstacleValue = obstacleValue + touchedObstacle.GetComponent<ObstacleValue_SC>()._obstacleValue;
            }
        }
        else
        {
            print("pas d'obstacle");
        }
    }

    //calcul de la précision brute (avant malus / bonus de l'environnement)
    public void FDP()
    {
        accuracyFalloff = distanceToPart / _maxRange;
        generalAccuracy = (_barrelAccuracy.Evaluate(accuracyFalloff) * 100) + _tankAccuracy - _inaccuracy;
        missChance = Mathf.Clamp(100f - generalAccuracy, 0f, 100f);
    }

    //déduit l'accuracy finale à partir de la fonction FDP, des valeurs de miss et des obstacles sur le chemin du tir 
    public void FinalAccuracy()
    {
        globalMiss = gameObject.GetComponentInParent<GlobalMissTransfert_SC>()._globalMiss;
        if (obstacleValue > 0f)
        {
            generalAccuracy = generalAccuracy - obstacleValue + localMiss + globalMiss;
        }
    }

    #endregion

    #region Fire region

    [Button(ButtonSizes.Large)]
    //gère le tir ainsi que les chances de miss et de scratch
    public void Fire()
    {
        if (targetedPart != null)
        {
            int random100 = Random.Range(0, 101); //nombre aléatoire entre un min (inclus) et un max (exclus)

            if(random100 > generalAccuracy)
            {
                scratchChance = ((0.2f * generalAccuracy) / missChance) * 100;
                Mathf.Clamp(scratchChance, 0, generalAccuracy);
                int randomScratch = Random.Range(0, Mathf.RoundToInt(generalAccuracy));

                if(randomScratch > scratchChance)
                {
                    print("Missed");
                    localMiss = localMiss + 5f;
                    globalMiss = globalMiss + 5f;
                }
                else
                {
                    print("Scratched");
                    localMiss = localMiss + 5f;
                    globalMiss = globalMiss + 5f;
                }

            }
            else
            {
                print("Hit");
                localMiss = 0f;
                globalMiss = 0f;
                ApplyDamage();
            }
            UpdateGlobalMiss();
        }
    }
    //va chercher de quel type de partie il s'agit pour ensuite calculer la quantité de dégâts subit
    public void ApplyDamage()
    {
        switch (targetedPart.GetComponent<ReferencePartsManager_SC>().partType)
        {
            case PartType.Barrel:
                {
                    targetedPartMaxIntegrity = tankStats_SC.tankStat.barrelIntegrity;
                    targetedPartActualIntegrity = tankStats_SC.tankStat.barrelIntegrity;
                    tankRawDamage = tankStats_SC.tankStat.rawDamage;
                    DamageCalculation();
                    break;
                }
            case PartType.Batteries:
                {
                    break;
                }
            case PartType.Breech:
                {
                    break;
                }
            case PartType.Frame:
                {
                    break;
                }
            case PartType.Radar:
                {
                    break;
                }
            case PartType.Radiator:
                {
                    break;
                }
            case PartType.RotativeStructure:
                {
                    break;
                }
            case PartType.TrackL:
                {
                    break;
                }
            case PartType.TrackR:
                {
                    break;
                }
            case PartType.Turret:
                {
                    break;
                }
        }
    }
    //calcul la quantité de dégâts qui doit être appliquée et envoi le résultat vers TankStat_SC
    public void DamageCalculation()
    {
        damageDealed = (1 - (targetedPartActualIntegrity / targetedPartMaxIntegrity)) * tankRawDamage;
    }

    

    // transmet les informations de miss globale entre les tank alliés
    public void UpdateGlobalMiss()
    {
        foreach (GameObject allied in alliedTanks)
        {
            allied.GetComponent<GlobalMissTransfert_SC>()._globalMiss = globalMiss;
        }
    }

    #endregion

    //fait apparaître les informations de tir dans la console
    public void ScopedPartInfo()
    {
        
        print("Distance de la partie = " + distanceToPart);
        print("Valeur de blocage = " + obstacleValue);
        print("Perte de précision = " + accuracyFalloff);
        print("Précision générale = " + generalAccuracy);
        print("Local miss = " + localMiss);
        print("Global miss = " + globalMiss);

    }

    //remet toutes les valeurs de tir à zéro
    public void ClearAll()
    {
        partsInRange.Clear();
        touchedObstacles.Clear();
        poolOfTargetedTanks.Clear();
        poolOfTargetedParts.Clear();

        targetedTank = null;
        targetedPart = null;
        distanceToPart = 0f;
        obstacleValue = 0f;
        accuracyFalloff = 0f;
        generalAccuracy = 0f;
        missChance = 0f;
        scratchChance = 0f;

        targetedPartMaxIntegrity = 0f;
        targetedPartActualIntegrity = 0f;
        tankRawDamage = 0f;
        damageDealed = 0f;
}

    //montre quel tank est actuellement sélectionné par le joueur
    public void OnDrawGizmos()
    {
        if(targetedPart != null)
        {
            Gizmos.DrawLine(transform.position, targetedPart.transform.position);
        }
    }
}
