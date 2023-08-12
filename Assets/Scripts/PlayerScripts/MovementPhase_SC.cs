using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementPhase_SC : MonoBehaviour
{
    [Header("Script références")]
    public TankMouvement_SC tankMouvement_SC;
    public ControlsMouvements_SC controlsMouvements_SC;

    [OnValueChanged("Refresh")]
    [Range(0, 40)] public float cursorForwardValue;

    [OnValueChanged("Refresh")]
    [Range(-180f, 180f)] public float cursorRotationValue;

    private void Update()
    {
        /*
        if (Input.GetKeyDown(KeyCode.E))
        {
            BougerLeTank();
        }
        */
    }

    void Refresh()
    {
        controlsMouvements_SC._cursorForwardValue = cursorForwardValue;
        controlsMouvements_SC._cursorRotationValue = cursorRotationValue;
    }

    [Button(ButtonSizes.Large)]
    public void CalculDuMouvement()
    {
        tankMouvement_SC.MovementCalcul();
    }
    
    [Button(ButtonSizes.Large)]
    public void BougerLeTank()
    {
        tankMouvement_SC.MoveTank();
    }

    [Button(ButtonSizes.Large)]
    public void CalculDeRotation()
    {
        tankMouvement_SC.RotationCalcul();
    }

    [Button(ButtonSizes.Large)]
    public void RotaterLeTank()
    {
        tankMouvement_SC.RotateTank();
    }
}
