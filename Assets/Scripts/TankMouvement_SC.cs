using System;
using UnityEngine;

public class TankMouvement_S : MonoBehaviour
{
    private TankStats_SC tankStats;
    public float tankSpeed;

    public float timeByUnit = 5;
    public float incrementalDistance = 1;

    public float distanceToMove;
    public float timeToMove;
    
    private void Start()
    {
        tankStats = GetComponent<TankStats_SC>();
        tankSpeed = tankStats.tankStat.speed;
        timeByUnit = (2 - tankSpeed) * timeByUnit;
    }

    void MoveCursor(int factor)
    {
        distanceToMove += (incrementalDistance * Time.deltaTime) * factor;
        timeToMove = 
    }
    
    
}
