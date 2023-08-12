using System.Collections;
using System.Collections.Generic;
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

    private void Awake()
    {
        tankActionAsset = new TankActionAsset();
        tankMovement = tankActionAsset.TankMovement;

        tankMovement.Bouger.started += _nothing => movementPhase_SC.BougerLeTank();
        tankMovement.Cursor.performed += context => cursorValue = context.ReadValue<float>();
    }

    private void OnEnable()
    {
        tankActionAsset.Enable();
    }

    private void OnDisable()
    {
        tankActionAsset.Disable();
    }

    private void Update()
    {
        controlsMouvements_SC._cursorForwardValue += cursorValue;
    }
}
