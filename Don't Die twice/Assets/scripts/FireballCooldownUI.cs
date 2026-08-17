using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FireballCooldownUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image cooldownImage;
    [SerializeField] private TMP_Text cooldownText;

    [Header("Settings")]
    [SerializeField] private string readyText = "READY";
    [SerializeField] private bool hideTextWhenReady = false;

    private PlayerFireball playerFireball;

    private void Start()
    {
        FindPlayerFireball();

        UpdateUI();
    }

    private void Update()
    {
        if (playerFireball == null)
        {
            FindPlayerFireball();
        }

        UpdateUI();
    }

    private void FindPlayerFireball()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player1");

        if (player == null)
            return;

        playerFireball =
            player.GetComponent<PlayerFireball>();

        if (playerFireball == null)
        {
            playerFireball =
                player.GetComponentInChildren<PlayerFireball>(
                    true
                );
        }
    }

    private void UpdateUI()
    {
        if (playerFireball == null)
            return;

        float cooldown =
            playerFireball.CooldownRemaining;

        float maxCooldown =
            playerFireball.FireballCooldown;

        float normalizedCooldown = 0f;

        if (maxCooldown > 0f)
        {
            normalizedCooldown =
                Mathf.Clamp01(
                    cooldown / maxCooldown
                );
        }

        if (cooldownImage != null)
        {
            cooldownImage.fillAmount =
                normalizedCooldown;
        }

        if (cooldownText != null)
        {
            if (cooldown > 0f)
            {
                cooldownText.text =
                    cooldown.ToString("0.0");
            }
            else
            {
                if (hideTextWhenReady)
                {
                    cooldownText.text = "";
                }
                else
                {
                    cooldownText.text =
                        readyText;
                }
            }
        }
    }
}