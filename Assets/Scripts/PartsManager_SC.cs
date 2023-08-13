using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartsManager_SC : MonoBehaviour
{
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


    private void Awake()
    {
        Instantiate(barrelPart.partMesh, barrelPosition.position, Quaternion.identity, gameObject.transform);
        Instantiate(batteriesPart.partMesh, batteriesPosition.position, Quaternion.identity, gameObject.transform);
        Instantiate(breechPart.partMesh, breechPosition.position, Quaternion.identity, gameObject.transform);
        Instantiate(framePart.partMesh, framePosition.position, Quaternion.identity, gameObject.transform);
        Instantiate(radarPart.partMesh, radarPosition.position, Quaternion.identity, gameObject.transform);
        Instantiate(radiatorPart.partMesh, radiatorPosition.position, Quaternion.identity, gameObject.transform);
        Instantiate(rotativeStructurePart.partMesh, rotativeStructurePosition.position, Quaternion.identity, gameObject.transform);
        Instantiate(trackLPart.partMesh, trackLPosition.position, Quaternion.identity, gameObject.transform);
        Instantiate(trackRPart.partMesh, trackRPosition.position, Quaternion.identity, gameObject.transform);
        Instantiate(turretPart.partMesh, turretPosition.position, Quaternion.identity, gameObject.transform);
        print("oui");
    }
}
