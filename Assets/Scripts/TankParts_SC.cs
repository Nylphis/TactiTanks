using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankParts_SC : MonoBehaviour
{
    //Liste de toutes les parties destructibles du tank
    public List<GameObject> Parts = new List<GameObject>();

    //récupère tous les enfants de l'enfant à l'indice 0 pour les mettres dans la liste "Parts"
    private void Awake()
    {
        int childCount = transform.GetChild(1).childCount;

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(1).GetChild(i);
            Parts.Add(child.gameObject);
        }
    }
}
