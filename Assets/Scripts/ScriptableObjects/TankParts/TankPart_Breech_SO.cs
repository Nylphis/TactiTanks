using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/TankPart_Breech_SO")]
public class TankPart_Breech_SO : ScriptableObject
{
    [Header("Mesh construction")]

    public GameObject partMesh;

    [Header("Off game")]

    public bool isAChoosablePart; //est-ce que cette partie peut-être choisie dans le garage

    [Header("In game stats")]

    public bool isTargetable;
    public float partIntegrity;
    public float armorValue;

    [Header("Garage bonus")]

    public float upAccuracy;
    public float upTurretRotationSpeed;
    public float upReloading;

    [Header("Destruction malus")]

    public float downReloading;
}
