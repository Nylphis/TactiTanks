using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/TankPart_RotativeStructure_SO")]
public class TankPart_RotativeStructure_SO : ScriptableObject, ITankPart
{
    [Header("Mesh construction")]

    public GameObject partMesh;

    [Header("Off game")]

    public bool isAChoosablePart;

    [Header("In game stats")]

    public bool isTargetable;
    public float partIntegrity;
    public float armorValue;

    [Header("Destruction malus")]

    public float downTurretRotationSpeed;
    
    public void ApplyTo(TankParts_SC target)
    {
        target.partMesh = partMesh;
        target.isAChoosablePart = isAChoosablePart;
        target.isTargetable = isTargetable;
        target.partIntegrity = partIntegrity;
        target.armorValue = armorValue;
        target.downTurretRotationSpeed = downTurretRotationSpeed;
    }
}
