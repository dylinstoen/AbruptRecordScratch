using _Project.Scripts.Combat.BaseEnemy;
using _Project.Scripts.Gameplay.Combat.Enemies;
using System.Collections.Generic;
using UnityEngine;

public class EnemyEncounter : MonoBehaviour
{
    private HashSet<PlayerDetector> _enemies = new();
    public bool IsActive {  get; private set; }
    
    public void Register(PlayerDetector enemy) {
        _enemies.Add(enemy);
    }

    public void Unregister(PlayerDetector enemy) {
        _enemies.Remove(enemy);
    }

    public void Activate() {
        if (IsActive)
            return;
        IsActive = true;
    }
}
