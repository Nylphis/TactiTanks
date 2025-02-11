using System.Collections.Generic;
using UnityEngine;

public class TankColors_SC : MonoBehaviour
{
    [SerializeField] private List<GameObject> partsToChange;
    [SerializeField] private Material blueSquadMaterial;
    [SerializeField] private Material redSquadMaterial;

    private string tankTag;
    
    private void Start()
    {
        TankStats_SC tankStats = gameObject.GetComponentInParent<TankStats_SC>();
        tankTag = tankStats.tank.alliedTag;
        
        Material squadMaterial = (tankTag == "BlueTeam") ? blueSquadMaterial : redSquadMaterial; // si x == y alors x = a, sinon x = b

        foreach (GameObject part in partsToChange)
        {
            MeshRenderer meshRenderer = part.GetComponent<MeshRenderer>();
            Material[] rendererMaterials = meshRenderer.materials; // copie de l'array des matériaux de la part
            
            for (int i = 0; i < rendererMaterials.Length; i++)
            {
                rendererMaterials[i] = squadMaterial; // modification de la copie de l'array des matériaux de la part
            }
            meshRenderer.materials = rendererMaterials; // assignation de la copie de l'array à l'array d'origine
        }
    }
    
}
