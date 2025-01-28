using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using UnityEngine.InputSystem;
using UnityEngine;
using System.Numerics;

public class InputManager_SC : MonoBehaviour
{
    public TankActionAsset tankActionAsset;
    public TankActionAsset.TankMovementActions tankMovement;

    public MovementPhase_SC movementPhase_SC;
    public ControlsMouvements_SC controlsMouvements_SC;

    public float cursorValue;
    public float rotationCursorValue;

    /*
    private void Awake()
    {
        tankActionAsset = new TankActionAsset();
        tankMovement = tankActionAsset.TankMovement;

        tankMovement.Bouger.started += _nothing => movementPhase_SC.BougerLeTank();
        tankMovement.Rotate.started += _nothing => movementPhase_SC.RotaterLeTank();
        tankMovement.Stop.started += _nothing => movementPhase_SC.controlsMouvements_SC.StopTank();
        
        tankMovement.MoveCursor.performed += context => cursorValue = context.ReadValue<float>();
        tankMovement.RotationCursor.performed += context => rotationCursorValue = context.ReadValue<float>();

        //movementPhase_SC = gameObject.GetComponent<MovementPhase_SC>();
        controlsMouvements_SC = movementPhase_SC.controlsMouvements_SC;
    }

    private void OnEnable()
    {
        tankActionAsset.Enable();
    }

    private void OnDisable()
    {
        tankActionAsset.Disable();
    }

    private void FixedUpdate()
    {
        movementPhase_SC.controlsMouvements_SC.ModifyCursorRange(cursorValue);
        movementPhase_SC.controlsMouvements_SC.ModifyRotationCursor(rotationCursorValue);
    }
    */
}
