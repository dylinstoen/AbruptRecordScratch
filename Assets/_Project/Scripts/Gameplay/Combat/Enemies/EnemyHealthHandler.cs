using _Project.Scripts.Actors;
using KBCore.Refs;
using System;
using System.Collections;
using UnityEngine;

public class EnemyHealthHandler : MonoBehaviour
{
    [SerializeField] private bool destroyOnDeath = false;
    [SerializeField] private float timeTilDestroyed = 5f;
    [SerializeField] BoxCollider[] collidrs;
    
    [SerializeField, Self] private Health health;

    private void HealthChanged(int arg1, int arg2) {
    }

    public void Death() {
        foreach (var collider in collidrs) {
            collider.enabled = false;
        }
        if (!destroyOnDeath)
            return;
        StartCoroutine("DeathCoroutine");
    }
    IEnumerator DeathCoroutine() {
        yield return new WaitForSeconds(timeTilDestroyed);
        Destroy(gameObject);
    }


    private void OnEnable() {
        health.InternalDied += Death;
        health.HealthChanged += HealthChanged;
    }
    private void OnDisable() {
        health.InternalDied -= Death;
        health.HealthChanged -= HealthChanged;
    }
}
