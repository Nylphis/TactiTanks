using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.Rendering;

public class ScopeAndShoot_SC : MonoBehaviour
{
    [Header("Paramètres de tir")]
    [HideInInspector][Range(0, 50)] public float maxDistance;
    [HideInInspector][Range(0, 50)] public AnimationCurve barrelAccuracy;
    [HideInInspector][Range(0, 50)] public float tankAccuracy;
    [HideInInspector][Range(0, 50)] public float inaccuracy;
    [Range(0, 50)] public float generalAccuracy;
    [Range(0, 50)] public float distanceToEnemy;

    [Header("Paramètres de ciblage")]
    public GameObject targetedTank;
    [SerializeField]private List<GameObject> tankParts = new List<GameObject>();
    [SerializeField]private List<GameObject> partsInRange = new List<GameObject>();

    [SerializeField]private List<GameObject> touchedObstacles = new List<GameObject>();

    [Header("Debug part")]
    [SerializeField]private List<Vector3> partLocations = new List<Vector3>(); // sert actuellement pour dessiner les gizmos entre point de tire et cannon

    [Button(ButtonSizes.Large)]
    public void ScopeOnParts()
    {
        maxDistance = targetedTank.GetComponent<TankParts_SC>()._maxDistance;
        tankAccuracy = targetedTank.GetComponent<TankParts_SC>()._tankAccuracy;
        inaccuracy = targetedTank.GetComponent<TankParts_SC>()._inaccuracy;
        barrelAccuracy = targetedTank.GetComponent<TankParts_SC>()._barrelAccuracy;

        partsInRange.Clear();
        partLocations.Clear();
        touchedObstacles.Clear();

        tankParts = new List<GameObject>(targetedTank.GetComponent<TankParts_SC>().Parts);

        foreach (GameObject part in tankParts)
        {
            float distanceToPart = Vector3.Distance(part.transform.position, transform.position);
            distanceToEnemy = distanceToPart;
            //print(distanceToPart);
            if(distanceToPart <= maxDistance)
            {
                partsInRange.Add(part);
                partLocations.Add(part.transform.position);
            }
            
        }

        IsPartVisible();
        FDP();
    }

    public void IsPartVisible()
    {
        foreach (GameObject part in partsInRange)
        {
            RaycastHit[] hits = Physics.RaycastAll(transform.position, part.transform.position - transform.position, maxDistance);

            // Vérifie s'il y a des collisions
            if (hits.Length > 0)
            {
                // Parcourt tous les rayons touchés
                foreach (RaycastHit hit in hits)
                {
                    GameObject hitObject = hit.collider.gameObject;
                    // Ajoute les objets trouvés dans une liste
                    touchedObstacles.Add(hitObject);
                }
            }
        }
    }

    public void IsPartTouched()
    {

    }

    //calcul de la précision brute (avant malus / bonus de l'environnement)
    public void FDP()
    {
        //barrelAccuracy = maxDistance / distanceToEnemy;
        //generalAccuracy = barrelAccuracy + tankAccuracy - inaccuracy;
        print(generalAccuracy);
    }

    public void OnDrawGizmosSelected()
    {
        foreach (Vector3 partlocation in partLocations)
        {
            Gizmos.DrawLine(transform.position, partlocation);
        }
    }
}
