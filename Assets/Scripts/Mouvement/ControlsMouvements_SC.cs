using Sirenix.OdinInspector;
using UnityEngine;

public class ControlsMouvements_SC : MonoBehaviour
{
    [OnValueChanged("Refresh")]
    [Range(0, 40)] public float _cursorForwardValue;
    
    [OnValueChanged("Refresh")]
    [Range(-180f, 180f)] public float _cursorRotationValue;
    
    [Range(0.1f, 5)] public float incrementValue;
    
    private Transform cursorForward;
    private Transform cursorRotation;

    private void Update()
    {
        Refresh();
    }

    [ButtonGroup("Modify cursor distance")]
    [ButtonGroup("Modify cursor distance/Increment")]
    public void IncrementDistance()
    {
        ModifyCursorRange(incrementValue);
    }

    [ButtonGroup("Modify cursor distance/Decrement")]
    public void DecrementDistance()
    {
        ModifyCursorRange(-incrementValue);
    }
    
    
    private void ModifyCursorRange(float arg)
    {
        if (cursorForward == null)
        {
            cursorForward = GetComponent<TankMouvement_SC>().cursorTransform;
        }
        
        _cursorForwardValue = Mathf.Clamp(_cursorForwardValue + arg, 0, 40);
        Refresh();
    }

    void Refresh()
    {
        if (cursorForward == null)
        {
            cursorForward = GetComponent<TankMouvement_SC>().cursorTransform;
        }
        cursorForward.localPosition = new Vector3(0, 0, _cursorForwardValue);
        
        if (cursorRotation == null)
        {
            cursorRotation = GetComponent<TankMouvement_SC>().cursorRotation;
        }
        cursorRotation.localRotation = Quaternion.Euler(0, _cursorRotationValue, 0);
    }
}
