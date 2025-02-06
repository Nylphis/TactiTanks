using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class MovementPhase_SC : MonoBehaviour
{
    #region Variables
    
    private ChooseTank_SC chooseTank_SC;
    [HideInInspector] public TankMouvement_SC tankMouvement_SC;
    [HideInInspector] public MovementControl_SC movementControl_SC;

    [Header("Cursors Values")]
    [OnValueChanged("RefreshCursorsValues")]
    [Range(-40, 40)] public float cursorForwardValue;
    [OnValueChanged("RefreshCursorsValues")]
    [Range(-180f, 180f)] public float cursorRotationValue;
    
    [Header("Movement Values")]
    [SerializeField] private float _distanceToMove;
    [SerializeField] private float _angleToRotate;
    [SerializeField] private float _timeToMove;
    [SerializeField] private float _energyToMove;
    
    #endregion

    private void Awake()
    {
        chooseTank_SC = GetComponent<ChooseTank_SC>();
    }

    public void RefreshCursorsValues()
    {
        movementControl_SC.cursorForwardValue = cursorForwardValue;
        movementControl_SC.cursorRotationValue = cursorRotationValue;
        movementControl_SC.RefreshCursorsValues();
    }

    [Button(ButtonSizes.Large)]
    public void CalculDuMouvement()
    {
        tankMouvement_SC.MovementCalcul();
        UpdateValues();
    }
    
    [Button(ButtonSizes.Large)]
    public void BougerLeTank()
    {
        tankMouvement_SC.MoveTank();
        cursorForwardValue = 0f;
        RefreshCursorsValues();
        UpdateValues();
        chooseTank_SC.shootingPhase_SC.ClearAll();
    }

    [Button(ButtonSizes.Large)]
    public void CalculDeRotation()
    {
        tankMouvement_SC.RotationCalcul();
        UpdateValues();
    }

    [Button(ButtonSizes.Large)]
    public void PivoterLeTank()
    {
        tankMouvement_SC.RotateTank();
        cursorRotationValue = 0f;
        RefreshCursorsValues();
        UpdateValues();
        chooseTank_SC.shootingPhase_SC.ClearAll();
    }

    public void ClearAll()
    {
        cursorForwardValue = 0f;
        cursorRotationValue = 0f;
        RefreshCursorsValues();
        UpdateValues();
    }

    public void UpdateValues()
    {
        _distanceToMove = tankMouvement_SC.distanceToMove;
        _angleToRotate = tankMouvement_SC.angleToRotate;
        _timeToMove = tankMouvement_SC.timeToMove;
        _energyToMove = tankMouvement_SC.energyToMove;
    }
}
