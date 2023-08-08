using Sirenix.OdinInspector;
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
    
    private float tankSpeed;
    private TankStats_SC tankStats;
    
    [TitleGroup("Stats/Values by units")]
    [Range(0, 1)] public float timeByUnit = 5;
    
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
    [Wrap(-180f, 180f)]
    public float angleToRotate;

    private bool shouldMove;
    private bool shouldRotate;
    
    private void Start()
    {
        Setup();
    }

    private void Setup()
    {
        tankStats = GetComponent<TankStats_SC>();
        tankSpeed = tankStats.tankStat.speed;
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

    #region Forward
    
    [TitleGroup("Buttons")]
    [ButtonGroup("Buttons/ Mouvement Buttons")]
    void MovementCalcul()
    {
        //calcul de la distance ( distanceToMove ) entre le start et le curseur
        distanceToMove = Vector3.Distance(startPoint.position, cursorTransform.position);
        initialPosition = transform.position;
        positionToMove = transform.position + ( cursorTransform.position - startPoint.position);
        
        //calcul du temps ( timeToMove ) pris par le tank pour aller à sa destination
        //ce temps est calculé via une unité fixe ( timeByUnit ) modifiée par la vitesse du tank
        //vitesse allant de  0 à 100  pour un multiplicateur de déplacement allant de  0 à 2

        timeToMove = distanceToMove * timeByUnit;
        
        
        //calcul de l'energie necéssaire au déplacement du tank
        //elle est calculé en fonction du temps de déplacement

        energyToMove = timeToMove * energyToMoveByUnit;
    }

    private float elapsedTime;
    private Vector3 positionToMove;
    private Vector3 initialPosition;
    [ButtonGroup("Buttons/Mouvement Buttons")]
    void MoveTank()
    {
        shouldMove = true;
        if (elapsedTime < timeToMove)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / timeToMove);
            transform.position = Vector3.Lerp(initialPosition, positionToMove, t);
            return;
        }

        elapsedTime = 0;
        shouldMove = false;
    }
    #endregion

    #region Rotation
    
    [ButtonGroup("Buttons/Rotation Buttons")]
    void RotationCalcul()
    {
        //calcul de la distance de rotation entre le start et le curseur
        //finalAngle = Quaternion.ToEulerAngles();
        //initialAngle = transform.rotation;
        angleToRotate = initialAngle.z - finalAngle.z;
        
        //calcul du temps ( timeToMove ) pris par le tank pour aller à sa destination
        //ce temps est calculé via une unité fixe ( timeByUnit ) modifiée par la vitesse du tank
        //vitesse allant de  0 à 100  pour un multiplicateur de déplacement allant de  0 à 2

        timeToMove = angleToRotate * timeByAngle;
        
        
        //calcul de l'energie necéssaire au déplacement du tank
        //elle est calculé en fonction du temps de déplacement

        energyToMove = timeToMove * energyToRotateByUnit;
    }
    
    
    
    private Vector3 finalAngle;
    private Vector3 initialAngle;
    [ButtonGroup("Buttons/Rotation Buttons")]
    void RotateTank()
    {
        shouldRotate = true;
        if (elapsedTime < timeToMove)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / timeToMove);
            //float calcul = Mathf.Lerp(initialAngle, finalAngle, t);

            //transform.rotation = Quaternion.Euler(transform.rotation.x, calcul, transform.rotation.z);
            return;
        }

        elapsedTime = 0;
        shouldRotate = false;
    }

    #endregion
}
