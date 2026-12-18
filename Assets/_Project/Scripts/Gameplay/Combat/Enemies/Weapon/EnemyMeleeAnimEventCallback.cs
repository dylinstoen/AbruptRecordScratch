using System;
using UnityEngine;

public class EnemyMeleeAnimEventCallback : MonoBehaviour
{
    public event Action OnStartDamaging;
    public event Action OnFinishedDamaging;
    public event Action OnFinishedAttacking;
    public event Action OnFinishedHit;

    public void startDamaging() {
        OnStartDamaging?.Invoke();
    }
    public void finishedDamaging() {
        OnFinishedDamaging?.Invoke();
    }
    public void finishedAttacking() {
        OnFinishedAttacking?.Invoke();
    }
    public void finishedHit() {
        OnFinishedHit?.Invoke();
    }
}
