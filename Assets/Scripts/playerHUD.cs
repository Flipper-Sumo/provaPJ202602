using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class playerHUD : MonoBehaviour
{
    public Health playerHealth;
    public PlayerShooting playerShooting;

    public Image healthFill;       // Image com Image Type = Filled
    public TMP_Text healthText;
    public TMP_Text ammoText;

    void Update()
    {
        if (playerHealth != null)
        {
            if (healthFill != null)
                healthFill.fillAmount = (float)playerHealth.CurrentHealth / playerHealth.maxHealth;
            if (healthText != null)
                healthText.text = playerHealth.CurrentHealth + " / " + playerHealth.maxHealth;
        }

        if (playerShooting != null && ammoText != null)
            ammoText.text = "Munição: " + playerShooting.CurrentAmmo + " / " + playerShooting.maxAmmo;
    }
}