using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class TankMouvement_SC : MonoBehaviour
{
    [Header("Test")] 
    public bool startMove;
    public bool shouldMove;

    [Header("Stats")] public Transform cursorTransform;
    public Transform startPoint;
    public float tankSpeed;
    private TankStats_SC tankStats;

    public float timeByUnit = 5;
    public float energyByTimeUnit = 5;
    public float incrementalDistance = 1;

    public float distanceToMove;
    public float timeToMove;
    public float energyToMove;
    
    private void Start()
    {
        Setup();
    }

    private void Setup()
    {
        tankStats = GetComponent<TankStats_SC>();
        tankSpeed = tankStats.tankStat.speed;
        timeByUnit = timeByUnit * (tankSpeed * 2 / 100);
    }

    private void Update()
    {
        if (startMove)
        {
            startMove = false;
            MovementCalcul();
        }

        if (shouldMove)
        {
            MoveTank();
        }
    }

    void MovementCalcul()
    {
        //calcul de la distance ( distanceToMove ) entre le start et le curseur
        distanceToMove = Vector3.Distance(startPoint.position, cursorTransform.position);
        initialPosition = transform.position;
        positionToMove = transform.position + ( cursorTransform.position - startPoint.position);
        
        //calcul du temps ( timeToMove ) pris par le tank pour aller à sa destination
        //ce temps est calculé via une unité fixe ( timeByUnit ) modifiée par la vitesse du tank
        //vitesse allant de  0 à 100  pour un multiplicateur de déplacement allant de  0 à 2

        timeToMove = distanceToMove / timeByUnit;
        
        
        //calcul de l'energie necéssaire au déplacement du tank
        //elle est calculé en fonction du temps de déplacement

        energyToMove = timeToMove / energyByTimeUnit;
    }

    private float elapsedTime;
    private Vector3 positionToMove;
    private Vector3 initialPosition;
    void MoveTank()
    {
        if (elapsedTime < timeToMove)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / timeToMove);
            transform.position = Vector3.Lerp(initialPosition, positionToMove, t);
            return;
        }

        elapsedTime = 0;
        shouldMove = false;
    }
}
