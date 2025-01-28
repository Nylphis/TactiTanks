using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
public class PartsManager_SC : MonoBehaviour
{
    private TankStats_SC tankStats_SC;

    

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

    private void Awake()
    {
        tankStats_SC = GetComponentInParent<TankStats_SC>();
    }

    private void Start() // les fonctions suivantes sont mises au start pour être certain que l'awake des parts se soit terminé
    {
        ChangeTankColor();
        LaunchPartsSearch();
        SendStats();
    }
    
    private void ChangeTankColor()
    {
        switch (tankStats_SC.tank.alliedTag)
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
        GetComponentInParent<TankStats_SC>().GetPartObject();
        
    }

    //Envoi les stats de parties au script de référence TankStats, toujours formés de cette façon : stat = (bonus) + (malus)
    private void SendStats()
    {
        //envoi les stats de chaque scriptable composant le tank vers le script TankStat_SC
        tankStats_SC.tank.rawDamage = (barrelPart.upDamage) + (barrelPart.downDamage);
        tankStats_SC.tank.maxIntegrity = (tankStats_SC.tank.baseIntegrity + framePart.upGlobalIntegrity + trackLPart.upGlobalIntegrity + trackRPart.upGlobalIntegrity + turretPart.upGlobalIntegrity);
        tankStats_SC.tank.maxRange = (barrelPart.upRange + radarPart.upRange) + (radarPart.downRange);
        tankStats_SC.tank.tankAccuracy = (barrelPart.upAccuracy + breechPart.upAccuracy + radarPart.upAccuracy + turretPart.upAccuracy) + (barrelPart.downAccuracy + radarPart.downAccuracy);
        tankStats_SC.tank.reloadTime = (barrelPart.upReloading + breechPart.upReloading) + (breechPart.downReloading);
        tankStats_SC.tank.turretSpeed = (breechPart.upTurretRotationSpeed + turretPart.upTurretRotationSpeed) + (rotativeStructurePart.downTurretRotationSpeed);
        tankStats_SC.tank.offRoad = (trackLPart.upOffRoadSpeed + trackRPart.upOffRoadSpeed + radiatorPart.upOffRoadSpeed) + (radiatorPart.downOffRoadSpeed);
        tankStats_SC.tank.speed = (framePart.upSpeed + trackLPart.upSpeed + trackRPart.upSpeed + radiatorPart.upSpeed) + (trackLPart.downSpeed + trackRPart.downSpeed + radiatorPart.downSpeed);
        tankStats_SC.tank.maxEnergy = (batteriesPart.maxEnergy);

        //envoi l'intégrité de chaque partie composant le tank vers le script TankStat_SC
        tankStats_SC.tank.barrelIntegrity = (barrelPart.partIntegrity);
        tankStats_SC.tank.batteriesIntegrity = (batteriesPart.partIntegrity);
        tankStats_SC.tank.breechIntegrity = (breechPart.partIntegrity);
        tankStats_SC.tank.radarIntegrity = (radarPart.partIntegrity);
        tankStats_SC.tank.radiatorIntegrity = (radiatorPart.partIntegrity);
        tankStats_SC.tank.rotativeStructureIntegrity = (rotativeStructurePart.partIntegrity);
        tankStats_SC.tank.trackLIntegrity = (trackLPart.partIntegrity);
        tankStats_SC.tank.trackRIntegrity = (trackRPart.partIntegrity);

        //envoi la valeur de blindage des parties blindées vers le script TankStat_SC
        tankStats_SC.tank.plateBarrelIntegrity = (barrelPart.armorValue);
        tankStats_SC.tank.plateFrameFront = (framePart.armorValue);
        tankStats_SC.tank.plateFrameBack = (framePart.armorValue);
        tankStats_SC.tank.plateFrameLeft = (framePart.armorValue);
        tankStats_SC.tank.plateFrameRight = (framePart.armorValue);
        tankStats_SC.tank.plateTrackLIntegrity = (trackLPart.armorValue);
        tankStats_SC.tank.plateTrackRIntegrity = (trackRPart.armorValue);
        tankStats_SC.tank.plateTurretIntegrity = (turretPart.armorValue);
    }
}
*/
