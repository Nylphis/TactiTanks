using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootingPhase_SC : MonoBehaviour
{
    [Header("Script références")]
    public ScopeAndShoot_SC scopeAndShoot_SC;

    [Header("Information sur la cible")]
    public List<GameObject> _validTarget;
    public GameObject _targetedTank;
    public GameObject _targetedPart;
    public float _distanceToPart;
    public float _obstacleValue;
    public float _accuracyFalloff;
    public float _generalAccuracy;
    public float _missChance;
    public float _globalMiss;
    public float _localMiss;
    public float _scratchChance;

    [Button(ButtonSizes.Large)]
    public void TrouverLesEnnemisVisibles()
    {
        scopeAndShoot_SC.FindAnEnemy();
        UpdateValues();
    }

    [Button(ButtonSizes.Large)]
    public void ChoisirUneCible()
    {
        scopeAndShoot_SC.ChooseTarget();
        UpdateValues();
    }

    [Button(ButtonSizes.Large)]
    public void ChoisirUnePartie()
    {
        scopeAndShoot_SC.ChoosePartToShoot();
        UpdateValues();
    }

    [Button(ButtonSizes.Large)]
    public void ViserCettePartie()
    {
        scopeAndShoot_SC.ScopeOnPart();
        UpdateValues();
    }

    [Button(ButtonSizes.Large)]
    public void Tirer()
    {
        scopeAndShoot_SC.Fire();
        UpdateValues();
    }

    [Button(ButtonSizes.Large)]
    public void ClearAll()
    {
        scopeAndShoot_SC.ClearAll();
        UpdateValues();
    }

    public void UpdateValues()
    {
        _validTarget = scopeAndShoot_SC.validTarget;
        _targetedTank = scopeAndShoot_SC.targetedTank;
        _targetedPart = scopeAndShoot_SC.targetedPart;
        _distanceToPart = scopeAndShoot_SC.distanceToPart;
        _obstacleValue = scopeAndShoot_SC.obstacleValue;
        _accuracyFalloff = scopeAndShoot_SC.accuracyFalloff;
        _generalAccuracy = scopeAndShoot_SC.generalAccuracy;
        _missChance = scopeAndShoot_SC.missChance;
        _globalMiss = scopeAndShoot_SC.globalMiss;
        _localMiss = scopeAndShoot_SC.localMiss;
        _scratchChance = scopeAndShoot_SC.scratchChance;
    }
}
