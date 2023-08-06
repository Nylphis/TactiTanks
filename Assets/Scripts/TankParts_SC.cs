using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankParts_SC : MonoBehaviour
{
    [Header("Paramètres de tir")]
    [Range(0, 50)] public float _maxDistance;
    [Range(0, 50)] public float _tankAccuracy;
    [Range(0, 50)] public float _inaccuracy;

    public AnimationCurve _barrelAccuracy;

    //Liste de toutes les parties destructibles du tank
    public List <GameObject> Parts = new List <GameObject>();
}
