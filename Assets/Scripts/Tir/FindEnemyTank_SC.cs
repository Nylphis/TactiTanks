using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class FindEnemyTank_SC : MonoBehaviour
{
    [Header("Script références")]
    [HideInInspector] public ScopeAndShoot_SC scopeAndShoot_SC;
    [HideInInspector] public TankStats_SC tankStats_SC;

    [Header("Enemy values")]
    [HideInInspector] public string _enemyTag;
    public List<GameObject> enemyTanks = new List<GameObject>();
    public List<GameObject> validTarget = new List<GameObject>();

    private float _maxRange;

    public void Awake()
    {
        Setup();
        
        GameObject[] enemy = GameObject.FindGameObjectsWithTag(_enemyTag);

        foreach(GameObject enemyObj in enemy)
        {
            enemyTanks.Add(enemyObj);
        }
    }

    public void Setup()
    {
        tankStats_SC = gameObject.GetComponentInParent<TankStats_SC>();
        scopeAndShoot_SC = gameObject.GetComponent<ScopeAndShoot_SC>();
        _maxRange = tankStats_SC.tankStat.maxRange;
        _enemyTag = tankStats_SC.tankStat.enemyTag;
    }

    [Button(ButtonSizes.Large)]
    //Récupère les tank ennemis et check lequels sont à portée
    public void FindAnEnemy()
    {
       validTarget.Clear();
        foreach (var tank in enemyTanks)
        {
            float _distanceToEnemy = Vector3.Distance(tank.transform.position, transform.position);
            if (_distanceToEnemy <= _maxRange)
            {
                validTarget.Add(tank);
            }
        }
        //update le pool de tank à portée (et donc visable)
        scopeAndShoot_SC.SetTargetsPool();
    }
}
