using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Tank
{
    public enum tankType { light, medium, heavy}
    public string tankName;
    public tankType type;
    public List<GameObject> Parts = new List<GameObject>(); //Liste de toutes les parties visables du tank

    [Header("Squad")]
    public string alliedTag;
    public string enemyTag;

    [Header("Movement")]
    [Range(0, 200)] public float speed;
    [Range(0, 50)] public float offRoad;

    [Header("Shoot")]
    [Range(0, 50)] public float maxRange = 20f;
    [Range(0, 50)] public float tankAccuracy = 5f;
    [Range(0, 50)] public float inaccuracy = 2f;
    public AnimationCurve barrelAccuracy;
    [Range(0, 300)] public float turretSpeed;
    [Range(0, 300)] public float reloadTime;

    [Header("Damage")]
    [Range(0, 200)] public float rawDamage;
    public Armor[] defense;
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
    public float energyLeft;
    public Tank tankStat;

    //récupère tous les enfants de l'enfant à l'indice 0 pour les mettres dans la liste "Parts"
    private void Awake()
    {
        int childCount = transform.GetChild(1).childCount;

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(1).GetChild(i);
            tankStat.Parts.Add(child.gameObject);
        }
    }


}
