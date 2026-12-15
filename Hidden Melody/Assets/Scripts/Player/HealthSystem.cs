using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/*
 * Author: Clara Lönnkrans
 * Script for the health system. Controlls the healthbar and spawns healtsystem boss. 
 * 
 * Use: Add script to player.
 * Add canvas containing healthbar to healthbar
 * Add the healthbarfill image to fillImage
 * Add global volume to global volume
*/
public class HealthSystem : MonoBehaviour
{
    [Header("Health values")]
    private bool tickingDown = false;
    public bool startWithMaxHealth = false;
    [SerializeField] private float maxHealth = 100;
    public float currentHealth;
    private float loosePerSecond = 2f;

    private healthLevel currentHealthLevel; //used for healthbar color
    private PlayerRespawn checkpoints;
    bool isPlayerDead;

    [Header("HealthBar")]
    [SerializeField] public GameObject healthBar;
    [SerializeField] public Image fillImage;

    [SerializeField] private Volume globalVolume;
    private Vignette vignette;
    private ColorAdjustments colorAdjustments;
    private Color colorHPHigh, colorHPMedium, colorHPLow;
    private float timeSinceLostHealth = 0;
    private float invincibilityTimer = 0.8f;

    [Header("Canvas")]
    [SerializeField] LostLifeUI lostLifeCanvas;

    enum healthLevel
    {
        high, 
        medium, 
        low
    };
    public bool TickingDown
    {
        set { tickingDown = value; }
    }
    void Start()
    {
        if(startWithMaxHealth)
        {
            currentHealth = maxHealth;
            currentHealthLevel = healthLevel.high;
        }

        colorHPHigh = Color.yellowGreen;
        colorHPMedium = Color.orange;
        colorHPLow = Color.darkRed;
        fillImage.color = colorHPHigh;

        globalVolume.profile.TryGet(out vignette);
        vignette.intensity.value = 0;
        globalVolume.profile.TryGet(out colorAdjustments);
        colorAdjustments.saturation.value = 50;

        isPlayerDead = false;
        checkpoints = GetComponent<PlayerRespawn>();

    }

    void FixedUpdate()
    {
        if(isPlayerDead == false)
        {
            timeSinceLostHealth += Time.deltaTime;
            if (tickingDown)
            {
                LooseHealth(loosePerSecond * Time.deltaTime);
            }
            if (currentHealthLevel != healthLevel.high)
            {
                UpdateVignette();
                UpdateColor(); 
            }

            if (currentHealth > maxHealth / 2 && currentHealthLevel != healthLevel.high)
            {
                HighHealth();

            }
            else if (currentHealth <= maxHealth / 2 && currentHealth > maxHealth / 5 && currentHealthLevel != healthLevel.medium)
            {
                MediumHealth();
            }
            else if (currentHealth <= maxHealth / 5 && currentHealthLevel != healthLevel.low)
            {
                LowHealth();
            }
            fillImage.fillAmount = currentHealth / maxHealth;
            if (currentHealth <= 0)
            {
                KillPlayer();
            }
        }
    }
    public void LooseHealth (float damage)
    {
        if(timeSinceLostHealth > invincibilityTimer)
        {
            timeSinceLostHealth = 0;
            currentHealth -= damage;
            if (currentHealth < 0)
            { currentHealth = 0; }
        }
    }
    public void RegainAllHealth()
    {
        currentHealth = maxHealth;
    }
    public void RegainHealth(float healing)
    {
        currentHealth += healing;
        if(currentHealth > maxHealth) 
        { currentHealth = maxHealth; }
    }
    void KillPlayer()
    {
        isPlayerDead = true;
        tickingDown = false;
        lostLifeCanvas.OnLostLife();
        EnemyManager.instance.SirenDead();
    }
    public void GoBackToCheckpoint()
    {
        checkpoints.Respawn();
        LooseHealth(5);
    }
    public void RecoverPlayer()
    {
        isPlayerDead = false;
        tickingDown = false;
        checkpoints.Respawn();
        RegainAllHealth();
    }
    void HighHealth()
    {
        fillImage.color = colorHPHigh;
        currentHealthLevel = healthLevel.high;
        vignette.intensity.value = 0;
        colorAdjustments.saturation.value = 50;
    }
    void MediumHealth()
    {
        fillImage.color = colorHPMedium;
        currentHealthLevel = healthLevel.medium;
    }
    void LowHealth()
    {
        fillImage.color = colorHPLow;
        currentHealthLevel = healthLevel.low;
        EnemyManager.instance.SpawnSiren();
        //tickingDown = false;
    }
    void UpdateVignette()
    {
        vignette.intensity.value = (0.5f - (currentHealth/ maxHealth) + 0.1f);
    }
    void UpdateColor()
    {
        colorAdjustments.saturation.value = -100 + (currentHealth * 2);
    }
    
}
