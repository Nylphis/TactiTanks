using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public class ScopeAndShoot_SC : MonoBehaviour
{
    #region Variables

    private TankStats_SC tankStats_SC;
    private Transform shootingPoint;
    
    [Header("Paramètres de ciblage")]
    private List<GameObject> alliedTanks = new List<GameObject>();
    private List<GameObject> enemyTanks = new List<GameObject>();
    public List<GameObject> enemiesInRange = new List<GameObject>();
    public List<GameObject> validTarget = new List<GameObject>();
    [SerializeField] private List<GameObject> touchedObstacles = new List<GameObject>();
    [SerializeField] private List<GameObject> poolOfTargetedParts = new List<GameObject>();
    [SerializeField] private float maximumObstructionValue = 100f;
    
    [Header("Information sur la cible")]
    public GameObject targetedTank;
    public GameObject targetedPart;
    public float distanceToPart;
    public float obstacleValue;
    public float accuracyFalloff;
    public float generalAccuracy;
    public float missChance;
    public float globalMiss;
    public float localMiss;
    public float scratchChance;

    private int targetIndex;
    private int partIndex;
    private bool canShoot;
    
    private RaycastHit[] obstaclesHits = new RaycastHit[10];

    #endregion

    private void Awake()
    {
        Setup();
    }
    
    private void Setup()
    {
        tankStats_SC = gameObject.GetComponent<TankStats_SC>();
        shootingPoint = gameObject.transform.Find("ShootingPoint");
    }

    private void Start() // doit se lancer après l'awake de TankStats_SC qui détermine les alliés et les ennemis 
    {
        alliedTanks = tankStats_SC.tank.alliedTanks;
        enemyTanks = tankStats_SC.tank.enemyTanks;
    }
    
    #region Choosing target

    [Button(ButtonSizes.Large)]
    //Récupère les tank ennemis et check lequels sont à portée
    public void FindEnemiesInRange()
    {
        poolOfTargetedParts.Clear();
        foreach (var tank in enemyTanks)
        {
            float _distanceToEnemy = Vector3.Distance(tank.transform.position, shootingPoint.position);
            if (_distanceToEnemy <= tankStats_SC.tank.maxRange && !validTarget.Contains(tank))
            {
                validTarget.Add(tank);
            }
            else if (_distanceToEnemy > tankStats_SC.tank.maxRange && validTarget.Contains(tank))
            {
                validTarget.Remove(tank);
            }
        }

        if (validTarget.Count <= 0)
        {
            ClearAll();
            Debug.Log("Aucun ennemi n'est à portée de tir");
        }
    }
    
    [Button(ButtonSizes.Large)]
    public void ChooseTarget()
    {
        if (validTarget != null && validTarget.Count > 0) //update le pool de tank à portée seulement si il y a plus d'une cible à portée 
        {
            NextTarget(1);
        }
        else
        {
            ClearAll();
            Debug.Log("Aucune cible n'est à portée");
        }
    }
    
    private void NextTarget(int indexUp)
    {
        targetIndex = (targetIndex + indexUp + validTarget.Count) % validTarget.Count;
        targetedTank = validTarget[targetIndex];
        
        UpdateTargetableParts(targetedTank); //gère la récupération des parties visibles et non détruite
        
        /*
        AddVisibleTank(); //gère la visibilité des tanks ennemis

        if (validTarget != null && validTarget.Count > 0)
        {
            partIndex = 0; // set la part visée par défaut à la première de la liste
            NextTankPart(0);
        }
        else
        {
            Debug.Log("Aucun enemi à portée n'est ciblable");
        }
        */
        
        partIndex = 0; // set la part vis?e par d?faut ? la premi?re de la liste
        NextTankPart(0);
        
    }
    
    private void UpdateTargetableParts(GameObject target)
    {
        poolOfTargetedParts.Clear();
        List<GameObject> partsToAdd = new List<GameObject>(target.GetComponent<TankStats_SC>().tank.Parts);
        
        foreach (var part in partsToAdd) //ajoute à la liste des parties visables seulement celles qui sont visables selon leur script TankParts_SC
        {
            if (part.GetComponent<TankParts_SC>().isTargetable && part != null)
            {
                poolOfTargetedParts.Add(part);
            }
        }
    }
    
    private bool IsPartVisible(GameObject part)
    {
        if (part != null && part.GetComponent<TankParts_SC>().isTargetable)
        {
            float _distanceToPart = Vector3.Distance(part.transform.position, shootingPoint.position);
            FindObstacles(part, _distanceToPart);
            return ObstacleValue(touchedObstacles) < maximumObstructionValue;
        }
        return false;
    }
    
    private void AddVisibleTank()
    {
        if (poolOfTargetedParts.Count > 0 && !validTarget.Contains(targetedTank))
        {
            validTarget.Add(targetedTank);
        }
    }
    
    
    [Button(ButtonSizes.Large)]
    public void ChoosePartToShoot()
    {
        if (validTarget != null && validTarget.Count > 0)
        {
            if (poolOfTargetedParts != null && poolOfTargetedParts.Count > 0) //update le pool de tank à portée (et donc visable) seulement si il y a plus d'une cible à portée 
            {
                NextTankPart(1);
            }
            else
            {
                Debug.Log("Veuillez déjà choisir une cible parmi celles à portée");
            }
        }
        else
        {
            ClearAll();
            Debug.Log("Aucune cible valide, veuillez chercher les cibles à portée");
        }
    }

    private void NextTankPart(int indexUp)
    {
        if (validTarget.Contains(targetedTank))
        {
            partIndex = (partIndex + indexUp + poolOfTargetedParts.Count) % poolOfTargetedParts.Count;
            targetedPart = poolOfTargetedParts[partIndex];
        }
        else
        {
            poolOfTargetedParts.Clear();
            targetedPart = null;
            Debug.Log("Cette cible n'est plus valide, veuillez en choisir une autre");
        }
    }

    #endregion

    #region Scope region
    [Button(ButtonSizes.Large)]
    public void ScopeOnPart()
    {
        if (targetedPart != null)
        {
            float _distanceToPart = Vector3.Distance(targetedPart.transform.position, shootingPoint.position);
            distanceToPart = _distanceToPart;

            FindObstacles(targetedPart, distanceToPart);
            ObstacleValue(touchedObstacles);
            FDP();
            FinalAccuracy();
            canShoot = true;
        }
        else
        {
            Debug.Log("Veuillez d'abord viser une partie valide");
        }
    }

    //check si il y a un obstacle entre le point de tir et la partie visée, puis stock le/les obstacles dans une liste
    private void FindObstacles(GameObject target, float distanceToTarget)
    {
        touchedObstacles.Clear();

        int hitCount;
        
        do
        {
            //fait un raycast sans allocation de mémoire (évite de remplir le garbage collector)
            hitCount = Physics.RaycastNonAlloc(new Ray(shootingPoint.position, target.transform.position - shootingPoint.position), obstaclesHits, distanceToTarget);

            //si le tableau est plein, je double sa taille
            if (hitCount >= obstaclesHits.Length)
            {
                obstaclesHits = new RaycastHit[obstaclesHits.Length * 2];
            }
            else
            {
                break;
            }
        }
        while (true);
        
        // Vérifie s'il y a des collisions
        if (hitCount > 0)
        {
            for (int i = 0; i < hitCount; i++)
            {
                GameObject hitObject = obstaclesHits[i].collider.gameObject;
                touchedObstacles.Add(hitObject);
            }
            //retire du pool des obstacles l'objet visé pour ne prendre que les objets sur le chemin
            touchedObstacles.Remove(target);
        }
    }

    //calcul le montant total du bloquage entre le point de tir et la partie visée
    private float ObstacleValue(List<GameObject> obstacles)
    {
        obstacleValue = 0f;

        if(obstacles != null)
        {
            foreach (GameObject obstacle in obstacles)
            {
                obstacleValue += obstacle.GetComponent<ObstacleValue_SC>().obstacleValue;
            }
        }
        else
        {
            Debug.Log("Pas d'obstacle entre vous et la cible");
        }
        
        return obstacleValue;
    }

    //calcul de la précision brute (avant malus / bonus de l'environnement)
    private void FDP()
    {
        accuracyFalloff = distanceToPart / tankStats_SC.tank.maxRange;
        generalAccuracy = (tankStats_SC.tank.barrelAccuracy.Evaluate(accuracyFalloff) * 100) + tankStats_SC.tank.tankAccuracy - tankStats_SC.tank.inaccuracy;
        missChance = Mathf.Clamp(100f - generalAccuracy, 0f, 100f);
    }

    //déduit l'accuracy finale à partir de la fonction FDP, des valeurs de miss et des obstacles sur le chemin du tir 
    private void FinalAccuracy()
    {
        generalAccuracy = generalAccuracy - obstacleValue + localMiss + globalMiss;
    }

    #endregion

    #region Fire region

    [Button(ButtonSizes.Large)]
    //gère le tir ainsi que les chances de miss et de scratch
    public void Fire()
    {
        if (targetedPart != null && canShoot)
        {
            int random100 = Random.Range(0, 101); //nombre aléatoire entre un min (inclus) et un max (exclus)

            if(random100 > generalAccuracy)
            {
                scratchChance = ((0.2f * generalAccuracy) / missChance) * 100;
                Mathf.Clamp(scratchChance, 0, generalAccuracy);
                int randomScratch = Random.Range(0, Mathf.RoundToInt(generalAccuracy));

                if(randomScratch > scratchChance)
                {
                    Debug.Log("Missed");
                    localMiss = localMiss + 5f;
                    globalMiss = globalMiss + 5f;
                }
                else
                {
                    Debug.Log("Scratched");
                    localMiss = localMiss + 5f;
                    globalMiss = globalMiss + 5f;
                }

            }
            else
            {
                Debug.Log("Hit");
                localMiss = 0f;
                globalMiss = 0f;
                SendDamage();
            }
            UpdateGlobalMiss();
            ClearAll();
        }
        else
        {
            Debug.Log("Veuillez d'abord viser une partie valide");
        }
    }
    
    //envoi les dégats de base à la partie ciblée (la partie fait elle même le calcul de dégâts et d'intégrité restante sur le script "TankParts_SC"
    private void SendDamage()
    {
        targetedPart.GetComponent<TankParts_SC>().ReceiveDamage(tankStats_SC.tank.rawDamage);
    }
    
    // transmet les informations de miss globale entre les tank alliés
    private void UpdateGlobalMiss()
    {
        foreach (GameObject allied in alliedTanks)
        {
            allied.GetComponentInChildren<ScopeAndShoot_SC>().globalMiss = globalMiss;
        }
    }

    #endregion
    
    //remet toutes les valeurs de tir du tank à zéro (sauf localMiss et scratchChance qui se cumulent entre les tirs)
    [Button(ButtonSizes.Large)]
    public void ClearAll()
    {
        enemiesInRange.Clear();
        validTarget.Clear();
        touchedObstacles.Clear();
        poolOfTargetedParts.Clear();

        targetedTank = null;
        targetedPart = null;
        distanceToPart = 0f;
        obstacleValue = 0f;
        accuracyFalloff = 0f;
        generalAccuracy = 0f;
        missChance = 0f;
        canShoot = false;
    }

    //montre quel tank est actuellement sélectionné par le joueur
    private void OnDrawGizmos()
    {
        if(targetedPart != null)
        {
            Gizmos.DrawLine(shootingPoint.position, targetedPart.transform.position);
        }
    }
}
