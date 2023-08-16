using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/TankPart_Turret_SO")]
public class TankPart_Turret_SO : ScriptableObject
{
    [Header("Mesh construction")]

    public GameObject partMesh;

    [Header("Off game")]

    public bool isAChoosablePart; //est-ce que cette partie peut-être choisie dans le garage

    [Header("In game stats")]

    public bool isTargetable;
    public float partIntegrity;
    public float amrorValue;

    [Header("Garage bonus")]

    public float upGlobalIntegrity;
    public float upAccuracy;
    public float upTurretRotationSpeed;
}
