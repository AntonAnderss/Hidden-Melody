using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/*
 * Fix the thing in Update Color
 * 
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
    [SerializeField] private float loosePerSecond = 1f;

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
        colorAdjustments.saturation.value = 100;

        isPlayerDead = false;
        checkpoints = GetComponent<PlayerRespawn>();

    }

    void Update()
    {
        if(isPlayerDead == false)
        {
            if (tickingDown)
            {
                LooseHealth(loosePerSecond * Time.deltaTime);
            }
            if (currentHealthLevel != healthLevel.high)
            {
                UpdateVignette();
                if (currentHealthLevel == healthLevel.low)
                {
                    UpdateColor();
                }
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
        currentHealth -= damage;
        if (currentHealth < 0)
        {  currentHealth = 0; }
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
        colorAdjustments.saturation.value = -100 + (currentHealth * 5);
    }
    
}
