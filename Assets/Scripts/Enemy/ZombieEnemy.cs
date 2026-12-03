using NaughtyAttributes;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieEnemy : EnemyObject {
    NavMeshAgent meshAgent;
    AttackSphere attackSphere;
    float rotateSpeed = 2f;

    protected override void AwakeLoad() {
        meshAgent = GetComponent<NavMeshAgent>();
        attackSphere = GetComponent<AttackSphere>();
        //meshAgent.autoRepath = false;
    }
    protected override void EnemyAttack() {
        //Zombie attack trigger
        Collider[] hits = attackSphere.Attack();

        for (int i = 0; i < hits.Length; i++) {
            if (hits[i].gameObject != gameObject) {
                if (hits[i].TryGetComponent(out IDamageable idmg) && !hits[i].CompareTag("Enemy")) {
                    Debug.Log("Enemy attack here");
                    idmg.OnDamage(attackDamage);
                }
                if (hits[i].TryGetComponent(out IPunchable ipunch) && !hits[i].CompareTag("Enemy")) {
                    Debug.Log("Enemy punch objects here");
                    ipunch.Impact(transform.position);
                }
            }
        }

        SoundManager.Instance.PlayRandomSound(RandomAudioType.ZombieHittingSomeone, audioSource);
        currentState = EnemyState.Searching;
    }

    protected override void FixedMove() {

        meshAgent.SetDestination(trackTarget.transform.position);

        if (currentState != EnemyState.Stunned) {
            transform.LookAt(trackTarget.transform.position);
            Vector3 movedesire = meshAgent.desiredVelocity.normalized;


            rb.AddForce(movedesire * moveSpeed, ForceMode.Acceleration);
        }
        //meshAgent.CalculatePath() // This returns false if there is no path to take.
        //Maybe it can attack then to get objects out of the way

        base.FixedMove();
    }

    public void PlayFootStep(int left) {
        
    }


    [Button("Test damage numb")]
    public void TestDamage() {
        TakingDamage(Random.Range(1, 30));
    }

    public override void TakingDamage(int damage) {
        base.TakingDamage(damage);
        currentState = EnemyState.Stunned;
        SoundManager.Instance.PlayRandomSound(RandomAudioType.ZombieHit, audioSource);
    }
}
