using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.Rendering;

public class ScopeAndShoot_SC : MonoBehaviour
{
    public GameObject target;
    [SerializeField]private List<GameObject> targetedParts = new List<GameObject>();

    [Button(ButtonSizes.Large)]
    public void ScopeOnParts()
    {
         targetedParts = new List<GameObject>(target.GetComponent<TankParts_SC>().Parts);
    }
}
