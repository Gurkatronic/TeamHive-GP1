using MoreMountains.Feedbacks;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class Combat : MonoBehaviour
{
    PlayerLogic playerLogic;
    [SerializeField] BoxCollider attackHitbox;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AttackSphere attackSphere;
    [SerializeField] LayerMask normalAttackLayers;
    [SerializeField] LayerMask rageAttackLayers;
    public ParticleSystem rageParticleSystem;

    [SerializeField] MMF_Player hitConnectFlashPlayer;
    private Animator animator;
    int attackNumber = 0;

    float animationDelayAttackTime = 0.2f;


private void Awake()
    {
        playerLogic = GetComponent<PlayerLogic>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponentInChildren<Animator>();
        attackSphere.attackLayers = normalAttackLayers;
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (playerLogic.stunned || playerLogic.knockedDown) return;

        if (playerLogic.time - playerLogic.lastAttackTime >= playerLogic.attackCooldown)
        {
            if (context.started)
            {
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

                if (stateInfo.IsName("Jab"))
                {
                    attackNumber = 0;
                }
                else if (stateInfo.IsName("Headbutt"))
                {
                    attackNumber = 1;
                }
                else if (stateInfo.IsName("Uppercut"))
                {
                    attackNumber = 2;
                }
                else
                {
                    attackNumber = 0;
                }

                //attackNumber++;
                animator.SetTrigger("Attack");
                Invoke(nameof(Attack), animationDelayAttackTime);
                
                SoundManager.Instance.PlayRandomSound(RandomAudioType.Whiff, audioSource);
            }
        }
    }

    public void EnableHitbox()
    {
        attackHitbox.enabled = true;
        //spela ljud om ingen collider är damageble, annars annat ljud, använd bool i OnTriggerEnter för att kolla om det är damageble eller inte
    }

    public void Attack() {
        HandleAttack(attackSphere.Attack());
    }

    void HandleAttack(Collider[] colliders) {
        Debug.Log("Collided with " + colliders.Length);
        for(int i = 0; i < colliders.Length; i++) {

            if (colliders[i].gameObject != gameObject) {

                if (colliders[i].TryGetComponent(out IPunchable ipunch)) {
                    ipunch.Impact(transform.position);
                }
                if (colliders[i].TryGetComponent(out IDamageable idamage)) {
                    int damageRand = Random.Range(0, 6);
                    SoundManager.Instance.PlayRandomSound(RandomAudioType.Punch, audioSource);
                    hitConnectFlashPlayer.PlayFeedbacks();

                    //if()
                    playerLogic.AddKills(idamage.OnDamage(playerLogic.attacks[attackNumber] + damageRand));

                    if (playerLogic.killStreak >= playerLogic.streakNeededForRage && !playerLogic.rageMode)
                        RageActivated();
                }
            }

        }
    }
    
    public void DisableHitbox() {
        attackHitbox.enabled = false;
    }

    public void RageActivated() {

        audioSource.PlayOneShot(playerLogic.GetSoundEffect(PlayerSoundType.Ragemode));
        playerLogic.rageMode = true;
        rageParticleSystem.Play();
        attackSphere.attackLayers = rageAttackLayers;
    }

    public void RageDeactivated() {
        attackSphere.attackLayers = normalAttackLayers;
    }

    //void OnTriggerEnter(Collider other)
    //{
    //    if(other.TryGetComponent(out IPunchable ipunch))
    //    {
    //        ipunch.Impact(transform.position);
    //    }
    //    if (playerLogic.rageMode)
    //    {
    //        if (other != this)
    //        {
    //            IDamageable damageable = other.GetComponent<IDamageable>();
    //            if (damageable != null)
    //            {
    //                int rnd = UnityEngine.Random.Range(0, 6);
    //                playerLogic.AddKills(damageable.OnDamage(playerLogic.attacks[attackNumber]+rnd));
    //            }
    //        }

    //    }
    //    else
    //    {
    //        if (other.CompareTag("Enemy"))
    //        {
    //            IDamageable damageable = other.GetComponent<IDamageable>();
    //            if (damageable != null)
    //            {
    //                int rnd = UnityEngine.Random.Range(0, 6);
    //                playerLogic.AddKills(damageable.OnDamage(playerLogic.attacks[attackNumber]+rnd));
    //                SoundManager.Instance.PlayRandomSound(RandomAudioType.Punch, audioSource);
    //                if (playerLogic.killStreak >= playerLogic.streakNeededForRage)
    //                {
    //                    audioSource.PlayOneShot(playerLogic.GetSoundEffect(PlayerSoundType.Ragemode));
    //                    playerLogic.rageMode = true;
    //                    RageActivated();
    //                    rageParticleSystem.Play();
    //                }
    //            }
    //        }
            
    //    }
    //}
}
