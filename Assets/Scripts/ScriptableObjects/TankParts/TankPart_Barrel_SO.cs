using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/TankPart_Barrel_SO")]
public class TankPart_Barrel_SO : ScriptableObject, ITankPart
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

    public float upDamage;
    public float upRange;
    public float upAccuracy;
    public float upReloading;

    [Header("Destruction malus")]

    public float downDamage;
    public float downAccuracy;

    public void ApplyStatsTo(TankParts_SC target)
    {
        target.partMesh = partMesh;
        target.isAChoosablePart = isAChoosablePart;
        target.isTargetable = isTargetable;
        target.partActualIntegrity = partIntegrity;
        target.partMaxIntegrity = partIntegrity;
        target.armorValue = armorValue;
        target.upDamage = upDamage;
        target.upRange = upRange;
        target.upAccuracy = upAccuracy;
        target.upReloading = upReloading;
        target.downDamage = downDamage;
        target.downAccuracy = downAccuracy;
    }
}
