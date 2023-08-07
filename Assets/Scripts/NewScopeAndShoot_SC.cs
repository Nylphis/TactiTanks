using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewScopeAndShoot_SC : MonoBehaviour
{
    [Header("Références")]
    public FindEnemyTank_SC findEnemyTank_SC;

    [Header("Paramètres de tir")]
    [Range(0, 50)] public float maxDistance;
    [Range(0, 50)] public float tankAccuracy;
    [Range(0, 50)] public float inaccuracy;
    [Range(0, 50)] public float generalAccuracy;
    [Range(0, 50)] public float distanceToPart;
    public AnimationCurve barrelAccuracy;

    [Header("Paramètres de ciblage")]
    [SerializeField] private List<GameObject> tankParts = new List<GameObject>();
    [SerializeField] private List<GameObject> partsInRange = new List<GameObject>();
    [SerializeField] private List<GameObject> touchedObstacles = new List<GameObject>();

    [SerializeField] private List<GameObject> poolOfTargets = new List<GameObject>();

    public GameObject targetedTank;

    private int targetIndex = 0;

    [Header("Debug part")]
    [SerializeField] private List<Vector3> partLocations = new List<Vector3>(); // sert actuellement pour dessiner les gizmos entre point de tire et cannon

    public void SetTargetsPool()
    {
        poolOfTargets = findEnemyTank_SC.validTarget;
    }

    [Button(ButtonSizes.Large)]
    public void ChooseTarget()
    {
        NextTarget(1);
    }
    public void NextTarget(int indexUp)
    {
        targetIndex = (targetIndex + indexUp + poolOfTargets.Count) % poolOfTargets.Count;
        targetedTank = poolOfTargets[targetIndex];
    }

    [Button(ButtonSizes.Large)]
    public void ScopeOnParts()
    {
        partsInRange.Clear();
        partLocations.Clear();
        touchedObstacles.Clear();

        tankParts = new List<GameObject>(targetedTank.GetComponent<TankParts_SC>().Parts);

        foreach (GameObject part in tankParts)
        {
            float _distanceToPart = Vector3.Distance(part.transform.position, transform.position);
            distanceToPart = _distanceToPart;
            //print(distanceToPart);
            if (distanceToPart <= maxDistance)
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
        //barrelAccuracy = maxDistance / distanceToPart;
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
