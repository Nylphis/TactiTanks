using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/TankPart_Track_SO")]
public class TankPart_Track_SO : ScriptableObject, ITankPart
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

    public float upSpeed;
    public float upGlobalIntegrity;
    public float upOffRoadSpeed;

    [Header("Destruction malus")]

    public float downSpeed;
    
    public void ApplyTo(TankParts_SC target)
    {
        target.partMesh = partMesh;
        target.isAChoosablePart = isAChoosablePart;
        target.isTargetable = isTargetable;
        target.partIntegrity = partIntegrity;
        target.armorValue = armorValue;
        target.upSpeed = upSpeed;
        target.upGlobalIntegrity = upGlobalIntegrity;
        target.upOffRoadSpeed = upOffRoadSpeed;
        target.downSpeed = downSpeed;
    }
}
