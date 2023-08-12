using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

public class ControlsMouvements_SC : MonoBehaviour
{
    [OnValueChanged("Refresh")]
    [Range(0, 40)] public float _cursorForwardValue;
    
    [OnValueChanged("Refresh")]
    [Range(-180f, 180f)] public float _cursorRotationValue;
    
    [Range(0.1f, 5)] public float incrementValue;

    public Transform tankTransform;
    public Transform leftUpEmitter;
    public Transform leftDownEmitter;
    public Transform rightUpEmitter;
    public Transform rightDownEmitter;
    
    private Transform cursorForward;
    private Transform cursorRotation;
    
    bool launchForwardCalcul;
    bool blockForwardCursor;
    
    bool launchRotationCalcul;

    private void Update()
    {
        Refresh();
    }
    
    public void ModifyCursorRange(float arg)
    {
        //null check
        if (cursorForward == null)
        {
            cursorForward = GetComponent<TankMouvement_SC>().cursorTransform;
        }
        
        blockForwardCursor = ForwardProximitySensor();
        
        //bloquage du mouvement du curseur
        if (blockForwardCursor & arg>0)
        {
            print("cucked");
            return;
        }

        //modification du curseur en cours, détection des obstacles
        if (arg != 0)
        {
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


    private bool blockUpRotationCursor;
    private bool blockDownRotationCursor;
    public void ModifyRotationCursor(float arg)
    {
        //null check
        if (cursorRotation == null)
        {
            cursorRotation = GetComponent<TankMouvement_SC>().cursorRotation;
        }
        
        blockUpRotationCursor = UpRotationProximitySensor();
        blockDownRotationCursor = DownRotationProximitySensor();
        
        //bloquage du mouvement du curseur
        if (blockUpRotationCursor & arg > 0)
        {
            print("can't up");
            return;
        }
        
        if (blockDownRotationCursor & arg < 0)
        {
            print("can't down");
            return;
        }

        //modification du curseur en cours, détection des obstacles
        if (arg != 0)
        {
            launchRotationCalcul = true;
        }
        
        //modification du curseur terminée on lance le calcul
        if (arg == 0 && blockUpRotationCursor)
        {
            blockUpRotationCursor = false;
            blockDownRotationCursor = false;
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

    bool ForwardProximitySensor()
    {
        //left sensor
        Ray leftRay = new Ray(cursorForward.position, cursorForward.rotation * Vector3.up);
        RaycastHit leftHit;
        bool leftRaycast = Physics.Raycast(leftRay, out leftHit, 3.6f);
        
        //right sensor
        Ray rightRay = new Ray(cursorForward.position, cursorForward.rotation * Vector3.down);
        RaycastHit rightHit;
        bool rightRaycast = Physics.Raycast(rightRay, out rightHit, 3.6f);
        
        //return true if something is hit
        return (leftRaycast || rightRaycast);
    }

    private bool UpRotationProximitySensor()
    {
        //left down sensor
        Ray leftDownRay = new Ray(leftDownEmitter.position, cursorRotation.rotation * Vector3.forward);
        RaycastHit leftDownHit;
        bool leftDownRaycast =
            Physics.Raycast(leftDownRay, out leftDownHit, Mathf.Abs(leftDownEmitter.localPosition.z));

        //right up sensor
        Ray rightUpRay = new Ray(rightUpEmitter.position, cursorRotation.rotation * Vector3.back);
        RaycastHit rightUpHit;
        bool rightUpRaycast = Physics.Raycast(rightUpRay, out rightUpHit, rightUpEmitter.localPosition.z);
        
        leftDownRaycast = leftDownRaycast && leftDownHit.transform != tankTransform;
        rightUpRaycast = rightUpRaycast && rightUpHit.transform != tankTransform;

        //debug

        //return true if something is hit
        return (leftDownRaycast || rightUpRaycast);
    }

    private bool DownRotationProximitySensor()
    {
        //left up sensor
        Ray leftUpRay = new Ray(leftUpEmitter.position, cursorRotation.rotation * Vector3.back);
        RaycastHit leftUpHit;
        bool leftUpRaycast = Physics.Raycast(leftUpRay, out leftUpHit, leftUpEmitter.localPosition.z);
        
        //right Down sensor
        Ray rightDownRay = new Ray(rightDownEmitter.position, cursorRotation.rotation * Vector3.forward);
        RaycastHit rightDownHit;
        bool rightDownRaycast =
            Physics.Raycast(rightDownRay, out rightDownHit, Mathf.Abs(rightDownEmitter.localPosition.z));

        leftUpRaycast = leftUpRaycast && leftUpHit.transform != tankTransform;
        rightDownRaycast = rightDownRaycast && rightDownHit.transform != tankTransform;

        //debug

        //return true if something is hit
        return (leftUpRaycast || rightDownRaycast);
    }
    private void OnDrawGizmos()
    {
        if (cursorForward != null)
        {
            Gizmos.DrawRay(cursorForward.position, cursorForward.rotation * Vector3.up * 3.6f);
            Gizmos.DrawRay(cursorForward.position, cursorForward.rotation * Vector3.down * 3.6f);
        }

        if (cursorRotation != null)
        {
            Gizmos.DrawRay(leftUpEmitter.position, cursorRotation.rotation * Vector3.back * 5.5f);
            Gizmos.DrawRay(leftDownEmitter.position, cursorRotation.rotation * Vector3.forward * 5.5f);
            Gizmos.DrawRay(rightUpEmitter.position, cursorRotation.rotation * Vector3.back * 5.5f);
            Gizmos.DrawRay(rightDownEmitter.position, cursorRotation.rotation * Vector3.forward * 5.5f);
        }
    }
}
