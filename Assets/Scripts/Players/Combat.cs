using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Combat : MonoBehaviour
{
    PlayerLogic playerLogic;
    [SerializeField] BoxCollider attackHitbox;
    [SerializeField] AudioSource audioSource;
    public ParticleSystem rageParticleSystem;
    private Animator animator;
    int attackNumber = 0;


private void Awake()
    {
        playerLogic = GetComponent<PlayerLogic>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponentInChildren<Animator>();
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
                EnableHitbox(); // call from animtation later
                SoundManager.Instance.PlayRandomSound(RandomAudioType.Whiff, audioSource);
            }
        }
    }

    public void EnableHitbox()
    {
        attackHitbox.enabled = true;
        //spela ljud om ingen collider är damageble, annars annat ljud, använd bool i OnTriggerEnter för att kolla om det är damageble eller inte
    }

    void Update()
    {
        if (attackHitbox.enabled && playerLogic.time - playerLogic.lastAttackTime > playerLogic.attackDuration)
        {
            //attackHitbox.enabled = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out IPunchable ipunch))
        {
            ipunch.Impact(transform.position);
        }
        if (playerLogic.rageMode)
        {
            if (other != this)
            {
                IDamageable damageable = other.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    int rnd = UnityEngine.Random.Range(0, 6);
                    playerLogic.AddKills(damageable.OnDamage(playerLogic.attacks[attackNumber]+rnd));
                }
            }

        }
        else
        {
            if (other.CompareTag("Enemy"))
            {
                IDamageable damageable = other.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    int rnd = UnityEngine.Random.Range(0, 6);
                    playerLogic.AddKills(damageable.OnDamage(playerLogic.attacks[attackNumber]+rnd));
                    SoundManager.Instance.PlayRandomSound(RandomAudioType.Punch, audioSource);
                    if (playerLogic.killStreak >= playerLogic.streakNeededForRage)
                    {
                        audioSource.PlayOneShot(playerLogic.GetSoundEffect(PlayerSoundType.Ragemode));
                        playerLogic.rageMode = true;
                        rageParticleSystem.Play();
                    }
                }
            }
            
        }
    }
}
