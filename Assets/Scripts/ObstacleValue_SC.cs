using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleValue_SC : MonoBehaviour
{
    //Ce script doit se trouver au même endroit que le collider de l'objet
    //Valeur d'obstacle à définir
    
    [Range(0f, 100f)] public float _obstacleValue;
}
