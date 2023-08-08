using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChooseTank_SC : MonoBehaviour
{
    [Header("Script références")]
    public ShootingPhase_SC shootingPhase_SC;

    public List<GameObject> alliedTanks = new List<GameObject>();

    public GameObject alliedTank01;
    public GameObject alliedTank02;
    public GameObject alliedTank03;

    public void Awake()
    {
        foreach(GameObject tank in alliedTanks)
        {
            if (tank.name.Equals("AlliedTank01"))
            {
                alliedTank01 = tank;
            }
            if (tank.name.Equals("AlliedTank02"))
            {
                alliedTank02 = tank;
            }
            if (tank.name.Equals("AlliedTank03"))
            {
                alliedTank03 = tank;
            }
        }

        shootingPhase_SC.findEnemyTank_SC = alliedTank01.GetComponentInChildren<FindEnemyTank_SC>();
        shootingPhase_SC.scopeAndShoot_SC = alliedTank01.GetComponentInChildren<ScopeAndShoot_SC>();
    }

    [ButtonGroup]
    public void Tank1()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.findEnemyTank_SC = alliedTank01.GetComponentInChildren<FindEnemyTank_SC>();
        shootingPhase_SC.scopeAndShoot_SC = alliedTank01.GetComponentInChildren<ScopeAndShoot_SC>();
    }

    [ButtonGroup]
    public void Tank2()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.findEnemyTank_SC = alliedTank02.GetComponentInChildren<FindEnemyTank_SC>();
        shootingPhase_SC.scopeAndShoot_SC = alliedTank02.GetComponentInChildren<ScopeAndShoot_SC>();
    }

    [ButtonGroup]
    public void Tank3()
    {
        shootingPhase_SC.ClearAll();
        shootingPhase_SC.findEnemyTank_SC = alliedTank03.GetComponentInChildren<FindEnemyTank_SC>();
        shootingPhase_SC.scopeAndShoot_SC = alliedTank03.GetComponentInChildren<ScopeAndShoot_SC>();
    }

}
