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

    [Header("Enemy values")]
    public string enemyTag;
    public List<GameObject> enemyTanks = new List<GameObject>();
    public List<GameObject> validTarget = new List<GameObject>();

    private float maxRange;

    public void Awake()
    {
        scopeAndShoot_SC = gameObject.GetComponent<ScopeAndShoot_SC>();
        maxRange = scopeAndShoot_SC.maxDistance;
        GameObject[] enemy = GameObject.FindGameObjectsWithTag(enemyTag);

        foreach(GameObject enemyObj in enemy)
        {
            enemyTanks.Add(enemyObj);
        }
    }

    [Button(ButtonSizes.Large)]
    //Récupère les tank ennemis et check lequels sont à portée
    public void FindAnEnemy()
    {
       validTarget.Clear();
        foreach (var tank in enemyTanks)
        {
            float _distanceToEnemy = Vector3.Distance(tank.transform.position, transform.position);
            if (_distanceToEnemy <= maxRange)
            {
                validTarget.Add(tank);
            }
        }
        //update le pool de tank à portée (et donc visable)
        scopeAndShoot_SC.SetTargetsPool();
    }
}
