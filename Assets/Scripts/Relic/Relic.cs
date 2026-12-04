using MoreMountains.Feedbacks;
using System;
using UnityEngine;

public class Relic : MonoBehaviour, IDamageable
{
    [Serializable]
    public class RelicSounds {
        [SerializeField] public AudioClip pickSound;
        [SerializeField] public AudioClip dropSound;
        [SerializeField] public AudioClip shockWaveSound;
        [SerializeField] public AudioClip relicDeath;
        [SerializeField] public AudioClip relicDamaged;
        [SerializeField] public AudioClip relicWhispers;
    }
    public static Relic Instance;

    [SerializeField] UiHandDisplay uiHandDisplay;

    [SerializeField] RelicSounds sounds;
    [SerializeField] AudioSource audioSource;
    [SerializeField] Rigidbody rb;
    [SerializeField] int maxHealth = 5;
    [SerializeField] int currentHealth;
    [SerializeField] float maxHoldTime = 10f;
    [SerializeField] float holdSpeedMultiplier = 1f;
    [SerializeField] float backwardsSpeedMultiplier = 1f;
    [SerializeField] float slowInterval = 2f;
    [SerializeField] float slowPerStep = 0.1f;
    [SerializeField] float minSpeedMultiplier = 0.3f;
    [SerializeField] float stunDuration = 2f;
    [SerializeField] float pickupCooldown = 1f;
    [SerializeField] Vector3 holdOffset = new Vector3(0f, 2f, 0f);
    [SerializeField] float holdTimer = 0f;

    [Header("Throw settings")]
    [SerializeField] float upwardLift;
    [SerializeField] float throwStrength;

    [Header("Damage protection")]
    [SerializeField] bool damageProtectActive = false;
    [SerializeField] float protectMaxTime = 2;
    ActionTimer damageProtectTimer;

    [Header("Force Field after taken damage settings")]
    public float radius = 5f;
    public float pushForce = 500f;
    public float upwardsModifier = 0.5f;
    public LayerMask affectedLayers = 0;
    Vector3 directionForThrow;

    PlayerLogic holder;
    Collider relicCollider;
    float cooldownTimer = 0f;

    [Header("Feel components for Ticking")]
    [SerializeField] MMF_Player feelPlayerHit;
    [SerializeField] MMF_Player feelPlayerPickedUp;
    [SerializeField] MMF_Player feelPlayerGlow;
    [SerializeField] MMF_Player feelRelicOnGround;
    [SerializeField] float lowBeepDuration = 0.1f;
    [SerializeField] float highBeepDuration = 1f;
    [SerializeField] float lowScaleSpeed = 20;
    [SerializeField] float highScaleSpeed = 50;
    [SerializeField] float lowFlickerDur = 0.1f;
    [SerializeField] float highFlickerDur = 0.02f;
    MMF_Light glowLight;
    MMF_ScaleShake tickScaleShake;
    MMF_Flicker tickFlicker;
    [Space(10)]

    [Header("Starting game components")]
    [SerializeField] bool firstGrabbed = false;
    [SerializeField] Light tickLight;
    [SerializeField] GameObject startLight;

    private void Awake()
    {
        damageProtectTimer = new(protectMaxTime);
        relicCollider = GetComponent<Collider>();
        glowLight = feelPlayerGlow.GetFeedbackOfType<MMF_Light>();
        tickScaleShake = feelPlayerGlow.GetFeedbackOfType<MMF_ScaleShake>();
        tickFlicker = feelPlayerGlow.GetFeedbackOfType<MMF_Flicker>();

        relicCollider.isTrigger = true;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Initialize();
    }

    void Initialize()
    {
        currentHealth = maxHealth;
        uiHandDisplay.InitializeHand(maxHealth);
    }

    private void Update()
    {
        if (holder != null)
        {
            holdTimer += Time.deltaTime * holdSpeedMultiplier;

            if (holdTimer >= maxHoldTime)
            {
                holdTimer = maxHoldTime;
                OnMaxTimeReached();
            }
            else
            {
                int slowSteps = Mathf.FloorToInt(holdTimer / slowInterval);
                holder.relicSpeedMultiplier = Mathf.Max(minSpeedMultiplier, 1f - slowPerStep * slowSteps);
            }
        }
        else
        {
            holdTimer = Mathf.Max(0f, holdTimer - Time.deltaTime * backwardsSpeedMultiplier);

            if (!relicCollider.enabled)
            {
                cooldownTimer -= Time.deltaTime;
                if (cooldownTimer <= 0f)
                {
                    relicCollider.enabled = true;
                }
            }
        }

        float normalizedHoldTime = holdTimer / maxHoldTime;

        float glowTickTime = Mathf.Lerp(highBeepDuration, lowBeepDuration, normalizedHoldTime);
        float scaleTickTime = Mathf.Lerp(lowScaleSpeed, highScaleSpeed, normalizedHoldTime);
        float flickTickTime = Mathf.Lerp(lowFlickerDur, highFlickerDur, normalizedHoldTime);

        glowLight.Duration = glowTickTime;
        tickScaleShake.ShakeSpeed = scaleTickTime;
        tickFlicker.FlickerDuration = flickTickTime;

        if(holdTimer > 0.1f && !feelPlayerGlow.IsPlaying) {
            feelPlayerGlow.PlayFeedbacks();
        }


        if(damageProtectActive) {
            if(damageProtectTimer.UpdateTimer()) {
                damageProtectActive = false;
            }
        }

        rb.useGravity = !holder;

        //if (!holder) feelRelicOnGround.PlayFeedbacks();
    }

    private void LateUpdate()
    {
        if (holder != null)
        {
            transform.position = holder.transform.position + holdOffset;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collider touching relic: " + other.gameObject.name);
        if (holder != null || other.isTrigger) return;

        PlayerLogic player = other.GetComponent<PlayerLogic>();
        if (player == null || player.knockedDown || player.stunned) return;

        if(!firstGrabbed) {
            FirstPickup();
        }

        holder = player;
        audioSource.PlayOneShot(sounds.pickSound);
        holder.hasRelic = true;
        holder.throwChargeStartTime = 0f;
        relicCollider.enabled = false;
        feelPlayerPickedUp.PlayFeedbacks();
        Debug.Log("relic picked up by " + player.name);
    }

    void FirstPickup() {
        //Here the game should start with all its effects
        startLight.SetActive(false);
        tickLight.enabled = true;
        firstGrabbed = true;
        GameManager.Instance.RelicPickStart();
        Debug.Log("GAME start from relic");
    }

    public void Drop()
    {
        transform.position = holder.transform.position;
        holder.hasRelic = false;
        holder.relicSpeedMultiplier = 1f;
        holder = null;
        cooldownTimer = pickupCooldown;

        //Sound + Feedback
        audioSource.PlayOneShot(sounds.dropSound);
        feelPlayerPickedUp.PlayFeedbacks();
    }

    void OnMaxTimeReached()
    {
        Debug.Log("relic max time reached, stunning " + holder.name);
        PlayerLogic player = holder;
        Drop();
        player.Stun(stunDuration);
    }

    public int OnDamage(int damage)
    {
        damage = 1;
        if (damageProtectActive)
            return 0;

        TriggerPush();
        uiHandDisplay.TakeDamage();
        currentHealth -= damage;
        damageProtectActive = true;
        if (currentHealth <= 0) {
            Debug.Log("Relic is destroyed");
            audioSource.PlayOneShot(sounds.relicDeath);
            GameManager.Instance.GameLost();
            return 1;
        }
        else {
            audioSource.PlayOneShot(sounds.relicDamaged);
            return 0;
        }
    }

    public void TriggerPush()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius, affectedLayers);
        audioSource.PlayOneShot(sounds.shockWaveSound);
        JuiceManager.Instance.RelicTakingDamage();
        feelPlayerHit.PlayFeedbacks();

        foreach (Collider hit in hitColliders)
        {
            if (hit.gameObject == this.gameObject) continue;

            Rigidbody rb = hit.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.AddExplosionForce(pushForce, transform.position, radius, upwardsModifier, ForceMode.Impulse);
            }
        }
    }

    public void ThrowRelic(float charge)
    {
        directionForThrow = holder.transform.forward;
        holder.relicSpeedMultiplier = 1f;
        holder.hasRelic = false;
        holder = null;
        cooldownTimer = pickupCooldown;
        rb.AddForce((directionForThrow * charge * throwStrength), ForceMode.Impulse);
        
        
    }
}
