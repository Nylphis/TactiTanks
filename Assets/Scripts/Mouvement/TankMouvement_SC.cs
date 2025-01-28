using System;
using Sirenix.OdinInspector;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;

public class TankMouvement_SC : MonoBehaviour
{
    [BoxGroup("Stats")]
    [TitleGroup("Stats/Destination Transform")]
    public Transform cursorTransform;
    
    [TitleGroup("Stats/Destination Transform")]
    public Transform cursorRotation;
    
    [TitleGroup("Stats/Destination Transform")]
    public Transform startPoint;
    
    [SerializeField] private float tankSpeed;
    private TankStats_SC tankStats;
    
    [TitleGroup("Stats/Values by units")]
    [Range(0, 1)] public float timeByUnit = 0.3f;
    
    [TitleGroup("Stats/Values by units")]
    [Range(0, 1)] public float timeByAngle = 0.05f;
    
    [FormerlySerializedAs("energyToRotate")]
    [TitleGroup("Stats/Values by units")]
    [Range(0, 1)] public float energyToMoveByUnit = 0.5f;
    
    [TitleGroup("Stats/Values by units")]
    [Range(0, 1)] public float energyToRotateByUnit = 0.5f;

    [Title("Calculated values")]
    [PropertySpace(SpaceBefore = 5, SpaceAfter = 0)]
    public float distanceToMove;
    public float timeToMove;
    public float energyToMove;
    private float initialEnergy;
    [Wrap(-180f, 180f)]
    public float angleToRotate;


    [BoxGroup("Sensors Emitter", showLabel: false)] [TitleGroup("Sensors Emitter/Rotation Sensors")]
    public float xDistance, zDistance;
    [TitleGroup("Sensors Emitter/Rotation Sensors")]
    public Transform frontEmitter, rightEmitter, backEmitter, leftEmitter;

    [HideInInspector]public float direction;//sert à définir si le tank avance ou recule
    private float calcul;//sert à déterminé le sens de rotation du tank

    public Vector3 storedPosition;
    public Quaternion storedRotation;
    
    private bool shouldMove;
    public bool canMove;
    private bool shouldRotate;
    public bool canRotate;
    
    private void Start()
    {
        Invoke("Setup", 0.5f);
    }

    private void Setup() // doit être lancer après le start de TankStats_SC
    {
        tankStats = gameObject.GetComponent<TankStats_SC>();
        tankSpeed = tankStats.tank.speed;
        timeByUnit = timeByUnit * (tankSpeed * 2 / 100);
    }

    private void Update()
    {
        if (shouldMove)
        {
            MoveTank();
        }

        if (shouldRotate)
        {
            RotateTank();
        }
    }

    public void StopTank()
    {
        //stop la rotation et le mouvement du tank
        shouldMove = false;
        shouldRotate = false;
        
        //réinitialisation pour une réutilisation ultérieur
        elapsedTime = 0;
        timeToMove = 0;
        energyToMove = 0;
        
        distanceToMove = 0;
        angleToRotate = 0;
    }
    
    #region Forward

    [TitleGroup("Buttons")]
    [ButtonGroup("Buttons/ Mouvement Buttons")]
    public void MovementCalcul()
    {
        //calcul de la distance ( distanceToMove ) entre le start et le curseur
        distanceToMove = Vector3.Distance(startPoint.position, cursorTransform.position);
        initialPosition = transform.position;
        positionToMove = transform.position + ( cursorTransform.position - startPoint.position);
        
        //calcul de la direction du tank
        direction = Vector3.Dot(startPoint.localPosition.normalized, cursorTransform.localPosition.normalized); 
        
        //calcul du temps ( timeToMove ) pris par le tank pour aller à sa destination
        //ce temps est calculé via une unité fixe ( timeByUnit ) modifiée par la vitesse du tank
        //vitesse allant de  0 à 100  pour un multiplicateur de déplacement allant de  0 à 2

        timeToMove = distanceToMove * timeByUnit;
        
        
        //calcul de l'energie necéssaire au déplacement du tank
        //elle est calculé en fonction du temps de déplacement

        initialEnergy = tankStats.tank.energyLeft;
        energyToMove = timeToMove * energyToMoveByUnit;
        canMove = true;
    }

    private float elapsedTime;
    private Vector3 positionToMove;
    private Vector3 initialPosition;
    
    [ButtonGroup("Buttons/Mouvement Buttons")]
    public void MoveTank()
    {
        shouldMove = true;
        canMove = false;
        if (elapsedTime < timeToMove)
        {
            if (this.direction > 0)
            {
                if (ForwardProximitySensor())
                {
                    StopTank();
                    return;
                }
            }

            if (this.direction < 0)
            {
                if (BackwardProximitySensor())
                {
                    StopTank();
                    return;
                }
            }

            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / timeToMove);
            transform.position = Vector3.Lerp(initialPosition, positionToMove, t);
            
            //energy drain
            float lerpedValue = Mathf.Lerp(initialEnergy, initialEnergy - energyToMove, t);
            tankStats.tank.energyLeft = Mathf.Clamp(lerpedValue, initialEnergy - energyToMove, initialEnergy); 
            
            return;
        }

        elapsedTime = 0;
        shouldMove = false;
    }
    #endregion

    #region Rotation

    [ButtonGroup("Buttons/Rotation Buttons")]
    public void RotationCalcul()
    {
        //standardisation des rotation
        float tankRotation = transform.rotation.eulerAngles.y;
        float cursorRotationY = cursorRotation.rotation.eulerAngles.y;
        
        {//l'angle de rotation du tank est restreint entre -180° et 180°
            if (tankRotation > 180)
            {
                tankRotation -= 360;
                transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, tankRotation,
                    transform.rotation.eulerAngles.z);
            }

            if (tankRotation < -180)
            {
                tankRotation += 360;
                transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, tankRotation,
                    transform.rotation.eulerAngles.z);
            }
        }
        if (cursorRotationY > 180)
        {
            cursorRotationY -= 360;
        }
        if (cursorRotationY < -180)
        {
            cursorRotationY += 360;
        }

        //calcul de la distance de rotation entre le start et le curseur
        calcul = tankRotation - cursorRotationY; 
        if (calcul >= 0)
        {
            if (calcul > 180)
            {
                calcul -= 360;
            }
        }
        else
        {
            if (calcul < -180)
            {
                calcul += 360;
            }
        }
        
        angleToRotate = Mathf.Abs(calcul);
        initialAngle = new Vector3(transform.rotation.x, tankRotation, transform.rotation.z);
        finalAngle = new Vector3(transform.rotation.x, tankRotation - calcul, transform.rotation.z);
        
        
        //calcul du temps ( timeToMove ) pris par le tank pour aller à sa destination
        //ce temps est calculé via une unité fixe ( timeByUnit ) modifiée par la vitesse du tank
        //vitesse allant de  0 à 100  pour un multiplicateur de déplacement allant de  0 à 2

        timeToMove = angleToRotate * timeByAngle;
        
        
        //calcul de l'energie necéssaire au déplacement du tank
        //elle est calculé en fonction du temps de déplacement

        initialEnergy = tankStats.tank.energyLeft;
        energyToMove = timeToMove * energyToRotateByUnit;
        canRotate = true;
    }
    
    
    private Vector3 finalAngle;
    private Vector3 initialAngle;
    [ButtonGroup("Buttons/Rotation Buttons")]
    public void RotateTank()
    {
        shouldRotate = true;
        canRotate = false;
        if (elapsedTime < timeToMove)
        {
            if (this.calcul > 0)
            {
                if (LefttRotationProximitySensor())
                {
                    StopTank();
                    return;
                }
            }
            
            if (this.calcul < 0)
            {
                if (RightRotationProximitySensor())
                {
                    StopTank();
                    return;
                }
            }
            
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / timeToMove);
            Vector3 calcul = Vector3.Lerp(initialAngle, finalAngle, t);
            transform.rotation = Quaternion.Euler(calcul);
            
            //energy drain
            float lerpedValue = Mathf.Lerp(initialEnergy, initialEnergy - energyToMove, t);
            tankStats.tank.energyLeft = Mathf.Clamp(lerpedValue, initialEnergy - energyToMove, initialEnergy); 
            
            return;
        }

        elapsedTime = 0;
        shouldRotate = false;
    }

    #endregion

    #region Sensors

    bool ForwardProximitySensor()
    {
        print("checking front");
        
        //front sensor
        Ray frontRightRay = new Ray(frontEmitter.position, transform.rotation * Vector3.right);
        RaycastHit frontRightHit;
        bool frontRightRaycast =
            Physics.Raycast(frontRightRay, out frontRightHit, xDistance);
        
        //front sensor
        Ray frontLeftRay = new Ray(frontEmitter.position, transform.rotation * Vector3.left);
        RaycastHit frontLeftHit;
        bool frontLeftRaycast =
            Physics.Raycast(frontLeftRay, out frontLeftHit, xDistance);
        
        //front sensor
        Ray frontForwardRay = new Ray(frontEmitter.position, transform.rotation * Vector3.forward);
        RaycastHit frontForwardHit;
        bool frontForwardRaycast =
            Physics.Raycast(frontForwardRay, out frontForwardHit, 0.1f);
        
        //return true if something is hit
        return (frontRightRaycast || frontLeftRaycast || frontForwardRaycast);
    }

    bool BackwardProximitySensor()
    {
        print("checking back");
        //back left sensor
        Ray backLeftRay = new Ray(backEmitter.position, transform.rotation * Vector3.left);
        RaycastHit leftDownHit;
        bool leftDownRaycast =
            Physics.Raycast(backLeftRay, out leftDownHit, xDistance);
        
        //back right sensor
        Ray backRightRay = new Ray(backEmitter.position, transform.rotation * Vector3.right);
        RaycastHit backRightHit;
        bool backRightRaycast =
            Physics.Raycast(backRightRay, out backRightHit, xDistance);
        
        //front sensor
        Ray backBackwardRay = new Ray(backEmitter.position, transform.rotation * Vector3.back);
        RaycastHit backBackwardHit;
        bool backBackwardRaycast =
            Physics.Raycast(backBackwardRay, out backBackwardHit, 0.1f);
        
        //return true if something is hit
        return (leftDownRaycast || backRightRaycast || backBackwardRaycast);
    }

    private bool LefttRotationProximitySensor()
    {
        //RED
        //construction d'un ray
        //Ray nameRay = new Ray(emitter.position, tank.rotation * (direction vers le centre du tank sur l'axe Z));
        //RaycastHit nameHit
        //bool nameRaycast = Physics.Raycast(nameRay, out nameHit, Mathf.Abs(emitter.localPosition.z));
        
        //front sensor
        Ray frontRightRay = new Ray(frontEmitter.position, transform.rotation * Vector3.right);
        RaycastHit frontRightHit;
        bool frontRightRaycast =
            Physics.Raycast(frontRightRay, out frontRightHit, xDistance);
        
        //right sensor
        Ray rightBackwardRay = new Ray(rightEmitter.position, transform.rotation * Vector3.back);
        RaycastHit rightBackwardHit;
        bool rightBackwardRaycast = Physics.Raycast(rightBackwardRay, out rightBackwardHit, zDistance);
        
        //back sensor
        Ray backLeftRay = new Ray(backEmitter.position, transform.rotation * Vector3.left);
        RaycastHit leftDownHit;
        bool leftDownRaycast =
            Physics.Raycast(backLeftRay, out leftDownHit, xDistance);

        //left sensor
        Ray leftForwardRay = new Ray(leftEmitter.position, transform.rotation * Vector3.forward);
        RaycastHit leftForwardHit;
        bool leftForwardRaycast = Physics.Raycast(leftForwardRay, out leftForwardHit, zDistance);
        
        //return true if something is hit
        return (leftForwardRaycast || frontRightRaycast || leftDownRaycast || rightBackwardRaycast);
    }

    private bool RightRotationProximitySensor()
    {
        //GREEN RAYS
        //construction d'un ray
        //Ray nameRay = new Ray(emitter.position, tank.rotation * (direction vers le centre du tank sur l'axe Z));
        //RaycastHit nameHit
        //bool nameRaycast = Physics.Raycast(nameRay, out nameHit, Mathf.Abs(emitter.localPosition.z));
        
        //front sensor
        Ray frontLeftRay = new Ray(frontEmitter.position, transform.rotation * Vector3.left);
        RaycastHit frontLeftHit;
        bool frontLeftRaycast =
            Physics.Raycast(frontLeftRay, out frontLeftHit, xDistance);
        
        //right sensor
        Ray rightForwardRay = new Ray(rightEmitter.position, transform.rotation * Vector3.forward);
        RaycastHit rightRightHit;
        bool rightForwardRaycast = Physics.Raycast(rightForwardRay, out rightRightHit, zDistance);
        
        //back sensor
        Ray backRightRay = new Ray(backEmitter.position, transform.rotation * Vector3.right);
        RaycastHit backRightHit;
        bool backRightRaycast =
            Physics.Raycast(backRightRay, out backRightHit, xDistance);

        //left sensor
        Ray leftBackwardRay = new Ray(leftEmitter.position, transform.rotation * Vector3.back);
        RaycastHit leftBackwardHit;
        bool leftBackwardRaycast = Physics.Raycast(leftBackwardRay, out leftBackwardHit, zDistance);
        
        //return true if something is hit
        return (leftBackwardRaycast || frontLeftRaycast || backRightRaycast || rightForwardRaycast);
    }
    
    
    private void OnDrawGizmos()
    {
        Quaternion tankRotation = transform.rotation;
        
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(frontEmitter.position, tankRotation * Vector3.forward * 0.1f);
        Gizmos.DrawRay(backEmitter.position, tankRotation * Vector3.back * 0.1f);
        
        Gizmos.color = Color.red;
        Gizmos.DrawRay(frontEmitter.position, tankRotation * Vector3.right * xDistance);
        Gizmos.DrawRay(rightEmitter.position, tankRotation * Vector3.back * zDistance);
        Gizmos.DrawRay(backEmitter.position, tankRotation * Vector3.left * xDistance);
        Gizmos.DrawRay(leftEmitter.position, tankRotation * Vector3.forward * zDistance);
        
        Gizmos.color = Color.green;
        Gizmos.DrawRay(frontEmitter.position, tankRotation * Vector3.left * xDistance);
        Gizmos.DrawRay(rightEmitter.position, tankRotation * Vector3.forward * zDistance);
        Gizmos.DrawRay(backEmitter.position, tankRotation * Vector3.right * xDistance);
        Gizmos.DrawRay(leftEmitter.position, tankRotation * Vector3.back * zDistance);
    }
    #endregion
}
