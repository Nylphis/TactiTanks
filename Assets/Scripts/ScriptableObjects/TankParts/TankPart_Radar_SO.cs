using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/TankPart_Radar_SO")]
public class TankPart_Radar_SO : ScriptableObject, ITankPart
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
    public float upRange;

    [Header("Destruction malus")]

    public float downAccuracy;
    public float downRange;
    
    public void ApplyStatsTo(TankParts_SC target)
    {
        target.partMesh = partMesh;
        target.isAChoosablePart = isAChoosablePart;
        target.isTargetable = isTargetable;
        target.partActualIntegrity = partIntegrity;
        target.partMaxIntegrity = partIntegrity;
        target.armorValue = armorValue;
        target.upAccuracy = upAccuracy;
        target.upRange = upRange;
        target.downAccuracy = downAccuracy;
        target.downRange = downRange;
    }
}
