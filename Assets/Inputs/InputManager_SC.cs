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
    public MovementControl_SC movementControl_SC;

    public float cursorValue;
    public float rotationCursorValue;

    /*
    private void Awake()
    {
        tankActionAsset = new TankActionAsset();
        tankMovement = tankActionAsset.TankMovement;

        tankMovement.Bouger.started += _nothing => movementPhase_SC.BougerLeTank();
        tankMovement.Rotate.started += _nothing => movementPhase_SC.RotaterLeTank();
        tankMovement.Stop.started += _nothing => movementPhase_SC.movementControl_SC.StopTank();
        
        tankMovement.MoveCursor.performed += context => cursorValue = context.ReadValue<float>();
        tankMovement.RotationCursor.performed += context => rotationCursorValue = context.ReadValue<float>();

        //movementPhase_SC = gameObject.GetComponent<MovementPhase_SC>();
        movementControl_SC = movementPhase_SC.movementControl_SC;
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
        movementPhase_SC.movementControl_SC.ModifyCursorRange(cursorValue);
        movementPhase_SC.movementControl_SC.ModifyRotationCursor(rotationCursorValue);
    }
    */
}
