using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEditor.Rendering;
using UnityEngine;

public class ChooseTank_SC : MonoBehaviour
{
    [Header("Script références")]
    public ShootingPhase_SC shootingPhase_SC;
    public MovementPhase_SC movementPhase_SC;

    [Header("Squad informations")]
    public string redTag;
    public string blueTag;
    public List<GameObject> redTanks = new List<GameObject>();
    public List<GameObject> blueTanks = new List<GameObject>();

    public GameObject blueTank01;
    public GameObject blueTank02;
    public GameObject blueTank03;
    
    public GameObject redTank01;
    public GameObject redTank02;
    public GameObject redTank03;

    [Header("Gizmos related")]
    public GameObject actualTank;
    [Range(0, 50)] public float gizmosRadius = 20f;

    public void Awake()
    {
        Setup();
    }

    public void Setup()
    {
        shootingPhase_SC = gameObject.GetComponent<ShootingPhase_SC>();

        GameObject[] red = GameObject.FindGameObjectsWithTag(redTag);

        foreach (GameObject redObj in red)
        {
            redTanks.Add(redObj);
        }

        foreach (GameObject tank in redTanks)
        {
            if (tank.name.Equals("_RedTank01"))
            {
                redTank01 = tank;
            }
            if (tank.name.Equals("_RedTank02"))
            {
                redTank02 = tank;
            }
            if (tank.name.Equals("_RedTank03"))
            {
                redTank03 = tank;
            }
        }

        GameObject[] blue = GameObject.FindGameObjectsWithTag(blueTag);

        foreach (GameObject blueObj in blue)
        {
            blueTanks.Add(blueObj);
        }

        foreach (GameObject tank in blueTanks)
        {
            if (tank.name.Equals("_BlueTank01"))
            {
                blueTank01 = tank;
            }
            if (tank.name.Equals("_BlueTank02"))
            {
                blueTank02 = tank;
            }
            if (tank.name.Equals("_BlueTank03"))
            {
                blueTank03 = tank;
            }
        }
    }

    private void Start()
    {
        int randomStart = Random.Range(0, 2);
        if(randomStart == 0)
        {
            print("Red team start");
            actualTank = redTank01;
            shootingPhase_SC.findEnemyTank_SC = redTank01.GetComponentInChildren<FindEnemyTank_SC>();
            shootingPhase_SC.scopeAndShoot_SC = redTank01.GetComponentInChildren<ScopeAndShoot_SC>();
            movementPhase_SC.tankMouvement_SC = redTank01.GetComponent<TankMouvement_SC>();
            movementPhase_SC.controlsMouvements_SC = redTank01.GetComponent<ControlsMouvements_SC>();
            
        }
        else
        {
            print("Blue team start");
            actualTank = blueTank01;
            shootingPhase_SC.findEnemyTank_SC = blueTank01.GetComponentInChildren<FindEnemyTank_SC>();
            shootingPhase_SC.scopeAndShoot_SC = blueTank01.GetComponentInChildren<ScopeAndShoot_SC>();
            movementPhase_SC.tankMouvement_SC = blueTank01.GetComponent<TankMouvement_SC>();
            movementPhase_SC.controlsMouvements_SC = blueTank01.GetComponent<ControlsMouvements_SC>();
        }
    }

    #region Buttons


    [BoxGroup("Tanks", ShowLabel = true)]
    [TitleGroup("Tanks/Red tanks buttons")]
    [ButtonGroup("Tanks/Red tanks buttons/Buttons")]
    public void RedTank01()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.findEnemyTank_SC = redTank01.GetComponentInChildren<FindEnemyTank_SC>();
        shootingPhase_SC.scopeAndShoot_SC = redTank01.GetComponentInChildren<ScopeAndShoot_SC>();
        movementPhase_SC.tankMouvement_SC = redTank01.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = redTank01.GetComponent<ControlsMouvements_SC>();
        actualTank = redTank01;
    }

    [ButtonGroup("Tanks/Red tanks buttons/Buttons")]
    public void RedTank02()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.findEnemyTank_SC = redTank02.GetComponentInChildren<FindEnemyTank_SC>();
        shootingPhase_SC.scopeAndShoot_SC = redTank02.GetComponentInChildren<ScopeAndShoot_SC>();
        movementPhase_SC.tankMouvement_SC = redTank02.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = redTank02.GetComponent<ControlsMouvements_SC>();
        actualTank = redTank02;
    }

    [ButtonGroup("Tanks/Red tanks buttons/Buttons")]
    public void RedTank03()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.findEnemyTank_SC = redTank03.GetComponentInChildren<FindEnemyTank_SC>();
        shootingPhase_SC.scopeAndShoot_SC = redTank03.GetComponentInChildren<ScopeAndShoot_SC>();
        movementPhase_SC.tankMouvement_SC = redTank03.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = redTank03.GetComponent<ControlsMouvements_SC>();
        actualTank = redTank03;
    }

    [TitleGroup("Tanks/Blue tanks buttons")]
    [ButtonGroup("Tanks/Blue tanks buttons/Buttons")]
    public void BlueTank01()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.findEnemyTank_SC = blueTank01.GetComponentInChildren<FindEnemyTank_SC>();
        shootingPhase_SC.scopeAndShoot_SC = blueTank01.GetComponentInChildren<ScopeAndShoot_SC>();
        movementPhase_SC.tankMouvement_SC = blueTank01.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = blueTank01.GetComponent<ControlsMouvements_SC>();
        actualTank = blueTank01;
    }

    [ButtonGroup("Tanks/Blue tanks buttons/Buttons")]
    public void BlueTank02()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.findEnemyTank_SC = blueTank02.GetComponentInChildren<FindEnemyTank_SC>();
        shootingPhase_SC.scopeAndShoot_SC = blueTank02.GetComponentInChildren<ScopeAndShoot_SC>();
        movementPhase_SC.tankMouvement_SC = blueTank02.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = blueTank02.GetComponent<ControlsMouvements_SC>();
        actualTank = blueTank02;
    }

    [ButtonGroup("Tanks/Blue tanks buttons/Buttons")]
    public void BlueTank03()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.findEnemyTank_SC = blueTank03.GetComponentInChildren<FindEnemyTank_SC>();
        shootingPhase_SC.scopeAndShoot_SC = blueTank03.GetComponentInChildren<ScopeAndShoot_SC>();
        movementPhase_SC.tankMouvement_SC = blueTank03.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = blueTank03.GetComponent<ControlsMouvements_SC>();
        actualTank = blueTank03;
    }
    #endregion

    public void OnDrawGizmos()
    {
        if (actualTank != null)
        {
            Gizmos.DrawWireSphere(actualTank.transform.position, gizmosRadius);
        }
    }

}
