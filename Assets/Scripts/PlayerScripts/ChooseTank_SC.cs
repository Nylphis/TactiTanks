using System;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEditor.Rendering;
using UnityEngine;
using Random = UnityEngine.Random;

public class ChooseTank_SC : MonoBehaviour
{
    [Header("Script références")]
    private ShootingPhase_SC shootingPhase_SC;
    private MovementPhase_SC movementPhase_SC;
    private InputManager_SC inputManager_SC;

    [Header("Squad informations")]
    [SerializeField] private string redTag = "redTeam";
    [SerializeField] private string blueTag = "bleuTeam";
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
        movementPhase_SC = gameObject.GetComponent<MovementPhase_SC>();
        inputManager_SC = gameObject.GetComponent<InputManager_SC>();

        DefineRedTeam();
        DefineBlueTeam();
    }

    private void DefineRedTeam()
    {
        GameObject[] red = GameObject.FindGameObjectsWithTag(redTag);

        foreach (GameObject redObj in red)
        {
            redTanks.Add(redObj);
        }

        for (int i = 0; i < redTanks.Count; i++)
        {
            if (i == 0)
            {
                redTank01 = redTanks[i];
            }
            if (i == 1)
            {
                redTank02 = redTanks[i];
            }
            if (i == 2)
            {
                redTank03 = redTanks[i];
            }
        }
    }
    
    private void DefineBlueTeam()
    {
        GameObject[] blue = GameObject.FindGameObjectsWithTag(blueTag);

        foreach (GameObject blueObj in blue)
        {
            blueTanks.Add(blueObj);
        }

        for (int i = 0; i < blueTanks.Count; i++)
        {
            if (i == 0)
            {
                blueTank01 = blueTanks[i];
            }
            if (i == 1)
            {
                blueTank02 = blueTanks[i];
            }
            if (i == 2)
            {
                blueTank03 = blueTanks[i];
            }
        }
    }
    
    private void Start()
    {
        int randomStart = Random.Range(0, 2);
        if(randomStart == 0)
        {
            print("Red team start");
            actualTank = redTanks[0];
            shootingPhase_SC.scopeAndShoot_SC = redTank01.GetComponent<ScopeAndShoot_SC>();
            shootingPhase_SC.tankStats_SC = redTank01.GetComponent<TankStats_SC>();
            movementPhase_SC.tankMouvement_SC = redTank01.GetComponent<TankMouvement_SC>();
            movementPhase_SC.controlsMouvements_SC = redTank01.GetComponent<ControlsMouvements_SC>();
            //inputManager_SC.controlsMouvements_SC = redTank01.GetComponent<ControlsMouvements_SC>();
            
        }
        else
        {
            print("Blue team start");
            actualTank = blueTanks[0];
            shootingPhase_SC.scopeAndShoot_SC = blueTank01.GetComponent<ScopeAndShoot_SC>();
            shootingPhase_SC.tankStats_SC = blueTank01.GetComponent<TankStats_SC>();
            movementPhase_SC.tankMouvement_SC = blueTank01.GetComponent<TankMouvement_SC>();
            movementPhase_SC.controlsMouvements_SC = blueTank01.GetComponent<ControlsMouvements_SC>();
            //inputManager_SC.controlsMouvements_SC = blueTank01.GetComponent<ControlsMouvements_SC>();
        }
    }

    #region Buttons


    [BoxGroup("Tanks", ShowLabel = true)]
    [TitleGroup("Tanks/Red tanks buttons")]
    [ButtonGroup("Tanks/Red tanks buttons/Buttons")]
    public void RedTank01()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.scopeAndShoot_SC = redTank01.GetComponent<ScopeAndShoot_SC>();
        shootingPhase_SC.tankStats_SC = redTank01.GetComponent<TankStats_SC>();
        movementPhase_SC.tankMouvement_SC = redTank01.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = redTank01.GetComponent<ControlsMouvements_SC>();
        //inputManager_SC.controlsMouvements_SC = redTank01.GetComponent<ControlsMouvements_SC>();
        actualTank = redTank01;
    }

    [ButtonGroup("Tanks/Red tanks buttons/Buttons")]
    public void RedTank02()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.scopeAndShoot_SC = redTank02.GetComponent<ScopeAndShoot_SC>();
        shootingPhase_SC.tankStats_SC = redTank02.GetComponent<TankStats_SC>();
        movementPhase_SC.tankMouvement_SC = redTank02.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = redTank02.GetComponent<ControlsMouvements_SC>();
        //inputManager_SC.controlsMouvements_SC = redTank02.GetComponent<ControlsMouvements_SC>();
        actualTank = redTank02;
    }

    [ButtonGroup("Tanks/Red tanks buttons/Buttons")]
    public void RedTank03()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.scopeAndShoot_SC = redTank03.GetComponent<ScopeAndShoot_SC>();
        shootingPhase_SC.tankStats_SC = redTank03.GetComponent<TankStats_SC>();
        movementPhase_SC.tankMouvement_SC = redTank03.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = redTank03.GetComponent<ControlsMouvements_SC>();
       // inputManager_SC.controlsMouvements_SC = redTank03.GetComponent<ControlsMouvements_SC>();
        actualTank = redTank03;
    }

    [TitleGroup("Tanks/Blue tanks buttons")]
    [ButtonGroup("Tanks/Blue tanks buttons/Buttons")]
    public void BlueTank01()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.scopeAndShoot_SC = blueTank01.GetComponent<ScopeAndShoot_SC>();
        shootingPhase_SC.tankStats_SC = blueTank01.GetComponent<TankStats_SC>();
        movementPhase_SC.tankMouvement_SC = blueTank01.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = blueTank01.GetComponent<ControlsMouvements_SC>();
       // inputManager_SC.controlsMouvements_SC = blueTank01.GetComponent<ControlsMouvements_SC>();
        actualTank = blueTank01;
    }

    [ButtonGroup("Tanks/Blue tanks buttons/Buttons")]
    public void BlueTank02()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.scopeAndShoot_SC = blueTank02.GetComponent<ScopeAndShoot_SC>();
        shootingPhase_SC.tankStats_SC = blueTank02.GetComponent<TankStats_SC>();
        movementPhase_SC.tankMouvement_SC = blueTank02.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = blueTank02.GetComponent<ControlsMouvements_SC>();
       // inputManager_SC.controlsMouvements_SC = blueTank02.GetComponent<ControlsMouvements_SC>();
        actualTank = blueTank02;
    }

    [ButtonGroup("Tanks/Blue tanks buttons/Buttons")]
    public void BlueTank03()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.scopeAndShoot_SC = blueTank03.GetComponent<ScopeAndShoot_SC>();
        shootingPhase_SC.tankStats_SC = blueTank03.GetComponent<TankStats_SC>();
        movementPhase_SC.tankMouvement_SC = blueTank03.GetComponent<TankMouvement_SC>();
        movementPhase_SC.controlsMouvements_SC = blueTank03.GetComponent<ControlsMouvements_SC>();
       // inputManager_SC.controlsMouvements_SC = blueTank03.GetComponent<ControlsMouvements_SC>();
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
