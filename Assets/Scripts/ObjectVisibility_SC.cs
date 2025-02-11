using System;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class ObjectVisibility_SC : MonoBehaviour
{
    [SerializeField] private Transform target; // Objet à vérifier
    [SerializeField] private int rayCount = 5; // Nombre de raycasts à lancer
    [SerializeField] private float valeurIgnorance = 2f; // une valeur qui va servir pour ignorer les extrémités du mesh
    private List<Vector3> boundingPoints;

    [Button(ButtonSizes.Large)]
    public void CalculateVisibility()
    {
        if (IsTargetVisible())
            Debug.Log("Cible visible !");
    }
    
    private bool IsTargetVisible()
    {
        Bounds bounds = target.GetComponent<Renderer>().bounds;
        Vector3[] samplePoints = GetSamplePoints(bounds, rayCount);

        foreach (var point in samplePoints)
        {
            if (HasLineOfSight(transform.position, point))
                return true;
        }
        return false;
    }

    private bool HasLineOfSight(Vector3 startPoint, Vector3 endPoint)
    {
        RaycastHit hit;
        if (Physics.Raycast(startPoint, (endPoint - startPoint).normalized, out hit, Vector3.Distance(startPoint, endPoint)))
        {
            return hit.transform == target;
        }
        return false;
    }

    private Vector3[] GetSamplePoints(Bounds bounds, int count)
    {
        Vector3[] points = new Vector3[count];
        points[0] = bounds.center;  // Inclusion du centre dans l'array (nécessaire au bon fonctionnement)
        
        // Définition d'une marge proportionnelle à la taille du bounding box
        float marginX = bounds.size.x / valeurIgnorance;
        float marginY = bounds.size.y / valeurIgnorance;
        float marginZ = bounds.size.z / valeurIgnorance;

        // Nouvelles bornes internes
        Vector3 min = bounds.min + new Vector3(marginX, marginY, marginZ);
        Vector3 max = bounds.max - new Vector3(marginX, marginY, marginZ);

        for (int i = 1; i < count; i++)
        {
            points[i] = new Vector3(
                Random.Range(min.x, max.x),
                Random.Range(min.y, max.y),
                Random.Range(min.z, max.z)
            );
        }
        boundingPoints = points.ToList();
        return points;
    }

    [Button(ButtonSizes.Large)]
    public void ClearRays()
    {
        boundingPoints.Clear();
    }
    private void OnDrawGizmos()
    {
        if (boundingPoints != null && boundingPoints.Count > 0)
        {
            for (int i = 0; i < boundingPoints.Count; i++)
            {
                Gizmos.DrawLine(transform.position, boundingPoints[i]);
            }
        }
    }
}
