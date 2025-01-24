using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartsManager_SC : MonoBehaviour
{
    [Header("Script Reference")]
    public TankStats_SC tankStats_SC;

    [Header("Tank Parts Scriptable Objects")]
    public TankPart_Barrel_SO barrelPart;
    public TankPart_Batteries_SO batteriesPart;
    public TankPart_Breech_SO breechPart;
    public TankPart_Frame_SO framePart;
    public TankPart_Radar_SO radarPart;
    public TankPart_Radiator_SO radiatorPart;
    public TankPart_RotativeStructure_SO rotativeStructurePart;
    public TankPart_Track_SO trackLPart;
    public TankPart_Track_SO trackRPart;
    public TankPart_Turret_SO turretPart;

    [Header("Parts spawn transform reference")]
    public Transform barrelPosition;
    public Transform batteriesPosition;
    public Transform breechPosition;
    public Transform framePosition;
    public Transform radarPosition;
    public Transform radiatorPosition;
    public Transform rotativeStructurePosition;
    public Transform trackLPosition;
    public Transform trackRPosition;
    public Transform turretPosition;

    private GameObject trackL;
    private GameObject trackR;

    private void Awake()
    {
        tankStats_SC = GetComponentInParent<TankStats_SC>();
        InstantiateParts();
        ChangeTankColor();
        LaunchPartsSearch();
        SendStats();
    }
    
    private void InstantiateParts()
    {
        //instancie chaque gameObject présent dans les SO de références à la postion donnée par l'objet ancre associé
        Instantiate(barrelPart.partMesh, barrelPosition.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);
        Instantiate(batteriesPart.partMesh, batteriesPosition.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);
        Instantiate(breechPart.partMesh, breechPosition.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);
        Instantiate(framePart.partMesh, framePosition.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);
        Instantiate(radarPart.partMesh, radarPosition.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);
        Instantiate(radiatorPart.partMesh, radiatorPosition.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);
        Instantiate(rotativeStructurePart.partMesh, rotativeStructurePosition.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);
        trackL = Instantiate(trackLPart.partMesh, trackLPosition.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);
        trackR = Instantiate(trackRPart.partMesh, trackRPosition.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);
        Instantiate(turretPart.partMesh, turretPosition.position, Quaternion.LookRotation(gameObject.transform.forward), gameObject.transform);

        //set le type de track en fonction de quel côté il a été instancié
        trackL.GetComponent<ReferencePartsManager_SC>().partType = ReferencePartsManager_SC.PartType.TrackL;
        trackR.GetComponent<ReferencePartsManager_SC>().partType = ReferencePartsManager_SC.PartType.TrackR;
    }

    private void ChangeTankColor()
    {
        switch (tankStats_SC.tankStat.alliedTag)
        {
            case "BlueTeam":
                return;
            case "RedTeam" :
                return;
        }
    }

    //Lance la récupération de parties par le script TankStats
    private void LaunchPartsSearch()
    {
        GetComponentInParent<TankStats_SC>().SearchForParts();
    }

    //Envoi les stats de parties au script de référence TankStats, toujours formés de cette façon : stat = (bonus) + (malus)
    private void SendStats()
    {
        //envoi les stats de chaque scriptable composant le tank vers le script TankStat_SC
        tankStats_SC.tankStat.rawDamage = (barrelPart.upDamage) + (barrelPart.downDamage);
        tankStats_SC.tankStat.maxIntegrity = (tankStats_SC.tankStat.baseIntegrity + framePart.upGlobalIntegrity + trackLPart.upGlobalIntegrity + trackRPart.upGlobalIntegrity + turretPart.upGlobalIntegrity);
        tankStats_SC.tankStat.maxRange = (barrelPart.upRange + radarPart.upRange) + (radarPart.downRange);
        tankStats_SC.tankStat.tankAccuracy = (barrelPart.upAccuracy + breechPart.upAccuracy + radarPart.upAccuracy + turretPart.upAccuracy) + (barrelPart.downAccuracy + radarPart.downAccuracy);
        tankStats_SC.tankStat.reloadTime = (barrelPart.upReloading + breechPart.upReloading) + (breechPart.downReloading);
        tankStats_SC.tankStat.turretSpeed = (breechPart.upTurretRotationSpeed + turretPart.upTurretRotationSpeed) + (rotativeStructurePart.downTurretRotationSpeed);
        tankStats_SC.tankStat.offRoad = (trackLPart.upOffRoadSpeed + trackRPart.upOffRoadSpeed + radiatorPart.upOffRoadSpeed) + (radiatorPart.downOffRoadSpeed);
        tankStats_SC.tankStat.speed = (framePart.upSpeed + trackLPart.upSpeed + trackRPart.upSpeed + radiatorPart.upSpeed) + (trackLPart.downSpeed + trackRPart.downSpeed + radiatorPart.downSpeed);
        tankStats_SC.tankStat.maxEnergy = (batteriesPart.maxEnergy);

        //envoi l'intégrité de chaque partie composant le tank vers le script TankStat_SC
        tankStats_SC.tankStat.barrelIntegrity = (barrelPart.partIntegrity);
        tankStats_SC.tankStat.batteriesIntegrity = (batteriesPart.partIntegrity);
        tankStats_SC.tankStat.breechIntegrity = (breechPart.partIntegrity);
        tankStats_SC.tankStat.radarIntegrity = (radarPart.partIntegrity);
        tankStats_SC.tankStat.radiatorIntegrity = (radiatorPart.partIntegrity);
        tankStats_SC.tankStat.rotativeStructureIntegrity = (rotativeStructurePart.partIntegrity);
        tankStats_SC.tankStat.trackLIntegrity = (trackLPart.partIntegrity);
        tankStats_SC.tankStat.trackRIntegrity = (trackRPart.partIntegrity);

        //envoi la valeur de blindage des parties blindées vers le script TankStat_SC
        tankStats_SC.tankStat.plateBarrelIntegrity = (barrelPart.armorValue);
        tankStats_SC.tankStat.plateFrameFront = (framePart.armorValue);
        tankStats_SC.tankStat.plateFrameBack = (framePart.armorValue);
        tankStats_SC.tankStat.plateFrameLeft = (framePart.armorValue);
        tankStats_SC.tankStat.plateFrameRight = (framePart.armorValue);
        tankStats_SC.tankStat.plateTrackLIntegrity = (trackLPart.armorValue);
        tankStats_SC.tankStat.plateTrackRIntegrity = (trackRPart.armorValue);
        tankStats_SC.tankStat.plateTurretIntegrity = (turretPart.armorValue);
    }
}
