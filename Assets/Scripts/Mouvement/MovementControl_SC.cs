using Sirenix.OdinInspector;
using UnityEngine;

public class MovementControl_SC : MonoBehaviour
{
    private TankMouvement_SC tankMouvement_SC;
    
    [OnValueChanged("RefreshCursorsValues")]
    [Range(-40, 40)] public float cursorForwardValue;
    
    [OnValueChanged("RefreshCursorsValues")]
    [Range(-180f, 180f)] public float cursorRotationValue;
    
    [Range(0.1f, 5)] public float incrementValue = 1f;
   
    private Transform cursorForward;
    private Transform cursorRotation;
    
    private bool launchForwardCalcul;
    private bool launchRotationCalcul;

    private void Awake()
    {
        Setup();
    }

    private void Setup()
    {
        tankMouvement_SC = GetComponent<TankMouvement_SC>();
        cursorForward = GetComponent<TankMouvement_SC>().cursorTransform;
        cursorRotation = GetComponent<TankMouvement_SC>().cursorRotation;
    }
    
    public void RefreshCursorsValues()
    {
        //null check
        if (cursorForward != null && cursorRotation != null)
        {
            //maj des position et rotation des curseurs
            cursorForward.localPosition = new Vector3(0, 0, cursorForwardValue);
            cursorRotation.localRotation = Quaternion.Euler(0, cursorRotationValue, 0);
        }
    }
    
    /*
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
            tankMouvement_SC.canMove = false;
            tankMouvement_SC.canRotate = false;
            cursorRotationValue = 0;
            launchForwardCalcul = true;
        }
        
        //modification du curseur terminée on lance le calcul
        if (arg == 0 && launchForwardCalcul)
        {
            launchForwardCalcul = false;
            GetComponent<TankMouvement_SC>().MovementCalcul();
        }
        
        //clamping et maj de la valeur de position du curseur
        cursorForwardValue = Mathf.Clamp(cursorForwardValue + arg, -40, 40);
        RefreshCursorsValues();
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
            cursorForwardValue = 0;
            tankMouvement_SC.canMove = false;
            tankMouvement_SC.canRotate = false;
            launchRotationCalcul = true;
        }
        
        //modification du curseur terminée on lance le calcul
        if (arg == 0 & launchRotationCalcul)
        {
            launchRotationCalcul = false;
            GetComponent<TankMouvement_SC>().RotationCalcul();
        }
        
        //clamping et maj de la valeur de rotation du curseur
        cursorRotationValue += arg;

        
        //standardisation des valeurs
        if (cursorRotationValue > 180)
        {
            cursorRotationValue -= 360;
        }

        if (cursorRotationValue < -180)
        {
            cursorRotationValue += 360;
        }
        RefreshCursorsValues();
    }
    
    */
    
    public void ResetCursors()
    {
        cursorForwardValue = 0;
        cursorRotationValue = 0;
    }
}
