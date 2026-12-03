using DamageNumbersPro;
using MoreMountains.Feedbacks;
using System;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public abstract class EnemyObject : MonoBehaviour, IDamageable, IPunchable {
    [Serializable]
    protected enum EnemyState {
        Attacking,
        AttackCharge,
        Stunned,
        Searching,
        Moving,
        Spawning,
        Disabled
    }
    protected enum EnemySearchMethod {
        OnlyRelic,
        ClosePlayerOrRelic,
        OnlyPlayer
    }
    [Header("ENEMY IS IN STATE")]
    [SerializeField] protected EnemySearchMethod searchMethod = EnemySearchMethod.OnlyRelic;
    [SerializeField] protected  EnemyState currentState = EnemyState.Spawning;
    [SerializeField] protected float spawnTime = 0.5f;
    protected ActionTimer spawnTimer;

    [Header("Sound Stuff")]
    [SerializeField] protected AudioSource audioSource;

    [Header("Health Settings")]
    [SerializeField] protected int maxHealth = 50;
    [SerializeField] protected int currentHealth;
    [SerializeField] DamageNumber damageNumberPrefab;

    [Header("Search Settings")]
    [SerializeField] protected float playerSearchRange = 5f;
    [SerializeField] protected LayerMask playerLayer;

    [Header("Attack Information")]
    [SerializeField] protected Transform trackTarget;
    [SerializeField] protected bool moveAttack = false;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] protected float attackSpeed = 1f;
    [SerializeField] protected float attackCooldown = 0.5f;
    [SerializeField] protected int attackDamage = 1;
    [SerializeField] protected LayerMask attackLayers;
    protected ActionTimer attackTimer;
    [Space(10)]

    [Header("Movement")]
    [SerializeField] protected Rigidbody rb;
    [SerializeField] protected float moveSpeed = 5f;


    [Header("Disable Information")]
    [SerializeField] protected float stunTime = 1f;
    protected ActionTimer stunTimer;

    [Header("Feel")]
    [SerializeField] protected MMF_Player feelPlayer;
    [SerializeField] protected Animator animator;

    //Actions
    public Action<EnemyObject> enemyDead;

    [SerializeField] float attackAnimationDelay = 0.5f;




    private void Awake() {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
        if(audioSource == null) {
            audioSource = GetComponent<AudioSource>();
        }

        if(feelPlayer == null) {
            feelPlayer = GetComponent<MMF_Player>();
        }
        attackTimer = new(attackSpeed, attackCooldown);
        stunTimer = new(stunTime);
        spawnTimer = new(spawnTime);
        AwakeLoad();
    }

    protected virtual void AwakeLoad() {

    }

    public virtual void SpawnEnemy(Vector3 spawnPos) {
        currentState = EnemyState.Spawning;
        currentHealth = maxHealth;
        transform.position = spawnPos;
    }

    private void Update() {
        switch(currentState) {
            case EnemyState.Searching:
                FindTarget();
                break;

            case EnemyState.AttackCharge:
                if (!IsTargetInRange()) {
                    attackTimer.ResetTimer();
                    if (trackTarget != null) {
                        currentState = EnemyState.Moving;
                    }
                }
                else if (attackTimer.UpdateTimer()) {
                    currentState = EnemyState.Attacking;
                    EnemyAttack();
                }
                break;

            case EnemyState.Stunned:
                if(stunTimer.UpdateTimer()) {
                    currentState = EnemyState.Searching;
                }
                break;

            case EnemyState.Spawning:
                if(spawnTimer.UpdateTimer()) {
                    currentState = EnemyState.Searching;
                }
                break;
        }
    }

    private void FixedUpdate() {
        switch (currentState) {
            case EnemyState.Moving:
                if(trackTarget == null) {
                    currentState = EnemyState.Searching;
                    return;
                }
                FixedMove();
                break;
        }
    }

    /// <summary>
    /// Look for what to track, transition to whatever state feels necessary, but moving is usually the right choice in that case base.FindTarget()
    /// </summary>
    protected virtual void FindTarget() {
        switch(searchMethod) {
            case EnemySearchMethod.OnlyRelic:
                trackTarget = Relic.Instance.transform;

                break;

            case EnemySearchMethod.ClosePlayerOrRelic: //search for player, if it fails track the relic
                if (!FindPlayer()) 
                    trackTarget = Relic.Instance.transform;

                break;

            case EnemySearchMethod.OnlyPlayer:
                if(!FindPlayer()) {
                    Debug.Log("could not find player");
                    return;
                }
                break;
        }

        currentState = EnemyState.Moving;

    }

    bool FindPlayer() {
        Collider[] colliders = Physics.OverlapSphere(transform.position, playerSearchRange, playerLayer);
        float lowestRange = Mathf.Infinity;
        bool targetFound = false;

        for(int i = 0; i < colliders.Length; i++) {
            if (colliders[i].CompareTag("Player")) { //kan skicka denna, kan göra en range check för att se vilken som är närmast.
                Transform playerTrans = colliders[i].gameObject.transform;
                
                float rangeToPlayer = Vector3.Distance(transform.position, playerTrans.position);

                if (rangeToPlayer < lowestRange) {
                    lowestRange = rangeToPlayer;
                    trackTarget = playerTrans;
                    targetFound = true;
                }

            }
        }

        return targetFound;
    }

    /// <summary>
    /// Enemy is in state moving. This runs on the fixedupdate cycle
    /// </summary>
    protected virtual void FixedMove() {
        bool targetInRange = IsTargetInRange();
        if(moveAttack && targetInRange) {
            if(attackTimer.UpdateTimer()) {
                Invoke(nameof(EnemyAttack), attackAnimationDelay);
            }
        }
        else if(targetInRange) {
            animator.SetTrigger("Attack");
            currentState = EnemyState.AttackCharge;
        }
    }

    /// <summary>
    /// Checks if the tracktarget position is within the attack range.
    /// </summary>
    /// <returns>True if target is close, false if not</returns>
    protected bool IsTargetInRange() {
        if (trackTarget == null) {
            currentState = EnemyState.Searching;
            return false;
        }

        return Vector3.Distance(transform.position, trackTarget.position) < attackRange;
    }

    /// <summary>
    /// What the enemy does when the attack is ready
    /// </summary>
    protected abstract void EnemyAttack();

    /// <summary>
    /// Stunning, can be called multiple times, but will reset the stun timer and change the state to stunned.
    /// </summary>
    protected virtual void EnemyStunned() {
        stunTimer.ResetTimer();
        currentState = EnemyState.Stunned;
    }

    protected virtual void EnemyDead() {
        enemyDead?.Invoke(this);
        Debug.LogWarning("ENEMY DEAD");
        Destroy(gameObject);
    }

    public int OnDamage(int damage) {
        currentHealth -= damage;
        currentState = EnemyState.Stunned;
        if (currentHealth < 0) {
            Debug.Log("Enemy dead");
            EnemyDead();
            return 1;
        }
        else {
            TakingDamage(damage);
            return 0;
        }
    }

    public virtual void TakingDamage(int amount) {
        if(feelPlayer != null) {
            feelPlayer.PlayFeedbacks();
        }
        if(damageNumberPrefab != null) {
            DamageNumber dmgNumber = damageNumberPrefab.Spawn(transform.position, amount);
        }
    }

    public void RemoveMe() {
        currentState = EnemyState.Disabled;
        EnemyDead();
    }

    public void Impact(Vector3 fromPos) {
        Debug.Log("this is triggering");
        Vector3 rotateVector = new Vector3(40, 10, 0);
        Vector3 moveDir = (fromPos - transform.position).normalized;
        rb.AddTorque(rotateVector * 300, ForceMode.Impulse);
        rb.AddForce(moveDir * 50, ForceMode.Impulse);
    }
}
