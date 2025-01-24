using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/TankPart_Radiator_SO")]
public class TankPart_Radiator_SO : ScriptableObject, ITankPart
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
    public float upOffRoadSpeed;

    [Header("Destruction malus")]

    public float downSpeed; // uniquement sur le déplacement, pas sur la vitesse de rotation de tourelle
    public float downOffRoadSpeed;
    
    public void ApplyTo(TankParts_SC target)
    {
        target.partMesh = partMesh;
        target.isAChoosablePart = isAChoosablePart;
        target.isTargetable = isTargetable;
        target.partIntegrity = partIntegrity;
        target.armorValue = armorValue;
        target.upSpeed = upSpeed;
        target.upOffRoadSpeed = upOffRoadSpeed;
        target.downSpeed = downSpeed;
        target.downOffRoadSpeed = downOffRoadSpeed;
    }
}
