using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/TankPart_Batteries_SO")]
public class TankPart_Batteries_SO : ScriptableObject, ITankPart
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
    public float armorValue;
    
    public void ApplyStatsTo(TankParts_SC target)
    {
        target.partMesh = partMesh;
        target.isAChoosablePart = isAChoosablePart;
        target.isTargetable = isTargetable;
        target.partActualIntegrity = partIntegrity;
        target.partMaxIntegrity = partIntegrity;
        target.accuracyMalus = accuracyMalus;
        target.maxEnergy = maxEnergy;
        target.armorValue = armorValue;
    }
}
