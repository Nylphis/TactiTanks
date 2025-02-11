using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public class ShootingPhase_SC : MonoBehaviour
{
    #region Variables
    
    [HideInInspector] public ScopeAndShoot_SC scopeAndShoot_SC;
    [HideInInspector] public TankStats_SC tankStats_SC;

    [Header("Information sur la cible")]
    [SerializeField] private List<GameObject> _enemiesInRange;
    [SerializeField] private List<GameObject> _validTarget;
    [SerializeField] private GameObject _targetedTank;
    [SerializeField] private GameObject _targetedPart;
    [SerializeField] private float _distanceToPart;
    [SerializeField] private float _obstacleValue;
    [SerializeField] private float _accuracyFalloff;
    [SerializeField] private float _generalAccuracy;
    [SerializeField] private float _missChance;
    [SerializeField] private float _globalMiss;
    [SerializeField] private float _localMiss;
    [SerializeField] private float _scratchChance;
    [SerializeField] private float _rawDamage;
    [SerializeField] private float _enemyTankIntegrity;
    [SerializeField] private float _enemyPartsIntegrity;
    
    #endregion

    [Button(ButtonSizes.Large)]
    public void TrouverLesEnnemisVisibles()
    {
        scopeAndShoot_SC.FindEnemiesInRange();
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
        _enemiesInRange = scopeAndShoot_SC.enemiesInRange;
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
        _rawDamage = tankStats_SC.tank.rawDamage;
        //_enemyTankIntegrity = scopeAndShoot_SC.targetedTank?.GetComponent<TankStats_SC>()?.tank.maxIntegrity ?? 0f; // les "?" permettent d'éviter la NullReferenceException
        //_enemyPartsIntegrity = scopeAndShoot_SC.targetedPart?.GetComponent<TankParts_SC>()?.partActualIntegrity ?? 0f; // les "?" permettent d'éviter la NullReferenceException
    }
}
