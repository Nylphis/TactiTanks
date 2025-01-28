using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

public class ControlsMouvements_SC : MonoBehaviour
{
    [OnValueChanged("Refresh")]
    [Range(-40, 40)] public float _cursorForwardValue;
    
    [OnValueChanged("Refresh")]
    [Range(-180f, 180f)] public float _cursorRotationValue;
    
    [Range(0.1f, 5)] public float incrementValue = 1f;
   
    private Transform cursorForward;
    private Transform cursorRotation;
    
    bool launchForwardCalcul;
    bool launchRotationCalcul;

    private TankMouvement_SC _tankMouvementSc;
    private void Update()
    {
        Refresh();
    }

    private void Awake()
    {
        Setup();
    }

    private void Setup()
    {
        _tankMouvementSc = GetComponent<TankMouvement_SC>();
    }
    public void ModifyCursorRange(float arg)
    {
        //null check
        if (cursorForward == null)
        {
            cursorForward = GetComponent<TankMouvement_SC>().cursorTransform;
        }

        //modification du curseur en cours, détection des obstacles
        if (arg != 0)
        {
            _tankMouvementSc.canMove = false;
            _tankMouvementSc.canRotate = false;
            _cursorRotationValue = 0;
            launchForwardCalcul = true;
        }
        
        //modification du curseur terminée on lance le calcul
        if (arg == 0 && launchForwardCalcul)
        {
            launchForwardCalcul = false;
            GetComponent<TankMouvement_SC>().MovementCalcul();
        }
        
        //clamping et maj de la valeur de position du curseur
        _cursorForwardValue = Mathf.Clamp(_cursorForwardValue + arg, -40, 40);
        Refresh();
    }


    
    public void ModifyRotationCursor(float arg)
    {
        //null check
        if (cursorRotation == null)
        {
            cursorRotation = GetComponent<TankMouvement_SC>().cursorRotation;
        }
        
        //modification du curseur en cours
        if (arg != 0)
        {
            _cursorForwardValue = 0;
            _tankMouvementSc.canMove = false;
            _tankMouvementSc.canRotate = false;
            launchRotationCalcul = true;
        }
        
        //modification du curseur terminée on lance le calcul
        if (arg == 0 & launchRotationCalcul)
        {
            launchRotationCalcul = false;
            GetComponent<TankMouvement_SC>().RotationCalcul();
        }
        
        //clamping et maj de la valeur de rotation du curseur
        _cursorRotationValue += arg;

        
        //standardisation des valeurs
        if (_cursorRotationValue > 180)
        {
            _cursorRotationValue -= 360;
        }

        if (_cursorRotationValue < -180)
        {
            _cursorRotationValue += 360;
        }
        Refresh();
    }


    void Refresh()
    {
        //null checks
        if (cursorForward == null)
        {
            cursorForward = GetComponent<TankMouvement_SC>().cursorTransform;
        }
        
        if (cursorRotation == null)
        {
            cursorRotation = GetComponent<TankMouvement_SC>().cursorRotation;
        }
        
        //maj des position et rotation des curseurs
        cursorForward.localPosition = new Vector3(0, 0, _cursorForwardValue);
        cursorRotation.localRotation = Quaternion.Euler(0, _cursorRotationValue, 0);
    }

    public void StopTank()
    {
        _tankMouvementSc.StopTank();
        _cursorForwardValue = 0;
        _cursorRotationValue = 0;
    }
    
}
