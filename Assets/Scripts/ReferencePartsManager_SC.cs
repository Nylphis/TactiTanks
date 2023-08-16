using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReferencePartsManager_SC : MonoBehaviour
{
    public PartsManager_SC partsManager_SC;

    private void Awake()
    {
        partsManager_SC = GetComponentInParent<PartsManager_SC>();
    }
}
