// Character.cs
// =============================
using UnityEngine;
using UnityEngine.UI;

public class Character : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public int currentShield;
    public int shieldTurnsRemaining;
    public bool hasOneRoundShield = false;

    public Slider healthBar;
    public Slider shieldBar;
    
    public Text healthText;
    public Text shieldText;

    public Animator animator;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        UpdateShieldBar();
    }

    public void TakeDamage(int amount, bool ignoreShield = false)
    {
        if (hasOneRoundShield)
        {
            hasOneRoundShield = false;
            currentShield = 0;
            UpdateShieldBar();
            return;
        }

        if (!ignoreShield && currentShield > 0)
        {
            int remainingDamage = amount - currentShield;
            currentShield -= amount;

            if (currentShield < 0)
            {
                currentHealth -= Mathf.Abs(remainingDamage);
                currentShield = 0;
            }
        }
        else
        {
            currentHealth -= amount;
        }

        UpdateHealthBar();
        UpdateShieldBar();

        if (currentHealth <= 0)
        {
            GameManager.Instance.OnCharacterDefeated(this);
        }
    }


    public void AddShield(int amount, int duration = 0, bool oneRoundOnly = false)
    {
        currentShield = Mathf.Min(currentShield + amount, 100); 
        shieldTurnsRemaining = duration;
        hasOneRoundShield = oneRoundOnly;
        UpdateShieldBar();
    }

    public void Heal(int amount)
    {
        animator.SetTrigger("Heal");
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHealthBar();
    }

    public void PlayAttackAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Attack");
    }

    public void PlayDefenseAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Defend");
    }

    public void PlayHealAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Heal");
    }

    public void PlayHurtAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Hurt");
    }

    public void PlayDeadAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Dead");
    }


    public void UpdateHealthBar()
    {
        if (healthBar != null)
            healthBar.value = (float)currentHealth / maxHealth;
        if (healthText != null)
            healthText.text = $"HP: {currentHealth}/{maxHealth}";
    }

    public void UpdateShieldBar()
    {
        Debug.Log($"Updating Shield Bar: currentShield = {currentShield}");
        if (shieldBar != null)
        {
            shieldBar.value = (float)currentShield / 100f;
            Debug.Log($"Shield Bar Value Set to: {shieldBar.value}");
        }
        else
        {
            Debug.LogWarning("ShieldBar reference is missing!");
        }

        if (shieldText != null)
        {
            shieldText.text = $"Shield: {currentShield}";
            Debug.Log($"Shield Text Set to: {shieldText.text}");
        }
        else
        {
            Debug.LogWarning("ShieldText reference is missing!");
        }
    }

    public void TickShieldTurn()
    {
        if (!hasOneRoundShield && shieldTurnsRemaining > 0)
        {
            shieldTurnsRemaining--;
            if (shieldTurnsRemaining <= 0)
            {
                currentShield = 0;
                UpdateShieldBar();
            }
        }
    }

    public void SetLevelStats(int level)
    {
        maxHealth = 100 + (level - 1) * 100;
        currentHealth = maxHealth;
        currentShield = 0;
        shieldTurnsRemaining = 0;
        hasOneRoundShield = false;

        UpdateHealthBar();
        UpdateShieldBar();
    }

}

