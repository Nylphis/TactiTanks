using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/TankPart_Batteries_SO")]
public class TankPart_Batteries_SO : ScriptableObject
{
    [Header("Mesh construction")]

    public GameObject partMesh;

    [Header("Off game")]

    public bool isAChoosablePart; //est-ce que cette partie peut-être choisie dans le garage

    [Header("In game stats")]

    public bool isTargetable;
    public float partIntegrity;
    public float accuracyMalus;
    public float maxEnergy;
    public float amrorValue;
}
