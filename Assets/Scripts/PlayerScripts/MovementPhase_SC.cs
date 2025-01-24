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
    [Range(-40, 40)] public float cursorForwardValue;

    [OnValueChanged("Refresh")]
    [Range(-180f, 180f)] public float cursorRotationValue;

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
        if (tankMouvement_SC.canMove)
        {
            tankMouvement_SC.MoveTank();
            cursorForwardValue = 0f;
            Refresh();
        }
    }

    [Button(ButtonSizes.Large)]
    public void CalculDeRotation()
    {
        tankMouvement_SC.RotationCalcul();
    }

    [Button(ButtonSizes.Large)]
    public void RotaterLeTank()
    {
        if (tankMouvement_SC.canRotate)
        {
            tankMouvement_SC.RotateTank();
            cursorRotationValue = 0f;
            Refresh();
        }
    }
}
