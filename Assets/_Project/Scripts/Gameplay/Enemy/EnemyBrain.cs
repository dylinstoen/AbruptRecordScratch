using UnityEngine;
using UnityEngine.AI;
namespace _Project.Scripts.Gameplay.Enemy {
    public enum EnemyCombatStyle { Melee, Ranged }
    [RequireComponent(typeof(NavMeshAgent), typeof(EnemyHealth))]
    [DisallowMultipleComponent]
    public class EnemyBrain : MonoBehaviour {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start() {

        }

        // Update is called once per frame
        void Update() {

        }
    }
 }

