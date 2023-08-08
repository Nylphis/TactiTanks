using UnityEngine;

[System.Serializable]
public class Tank
{
    public enum tankType { light, medium, heavy}

    public string tankName;
    public tankType type;
    public float speed;
    public Armor[] defense;
    public float rawDamage;
    public float maxRange;
    public AnimationCurve precision;
    public float turretSpeed;
    public float reloadTime;
    public float offRoad;
}

[System.Serializable]
public class Armor
{
    public float intergrity;
    public float damageReduction;
}
public class TankStats_SC : MonoBehaviour
{
    private float energyMax = 50;
    public float enrgyLeft;
    public Tank tankStat;
    
}
