using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/TankPart_Frame_SO")]
public class TankPart_Frame_SO : ScriptableObject, ITankPart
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

    public float upGlobalIntegrity;
    public float upSpeed;

    [Header("Armor part")]

    public List<GameObject> armorParts;
    
    public void ApplyStatsTo(TankParts_SC target)
    {
        target.partMesh = partMesh;
        target.isAChoosablePart = isAChoosablePart;
        target.isTargetable = isTargetable;
        target.partActualIntegrity = partIntegrity;
        target.partMaxIntegrity = partIntegrity;
        target.armorValue = armorValue;
        target.upGlobalIntegrity = upGlobalIntegrity;
        target.upSpeed = upSpeed;
        target.armorParts = armorParts;
    }
}
