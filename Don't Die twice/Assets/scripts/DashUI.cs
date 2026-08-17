using UnityEngine;
using TMPro;

public class DashUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI cooldownText;

    private PlayerMovement playerMovement;

    private void Update()
    {
        FindPlayer();

        if (playerMovement == null)
            return;

        float cooldown =
            playerMovement.DashCooldownRemaining;

        if (cooldown <= 0f)
        {
            cooldownText.text = "READY";
        }
        else
        {
            cooldownText.text =
                cooldown.ToString("0.0");
        }
    }

    private void FindPlayer()
    {
        if (playerMovement != null)
        {
            if (playerMovement.gameObject.activeInHierarchy)
                return;

            playerMovement = null;
        }

        GameObject player =
            GameObject.FindGameObjectWithTag("Player1");

        if (player == null)
            return;

        PlayerMovement movement =
            player.GetComponent<PlayerMovement>();

        if (movement == null)
            return;

        playerMovement = movement;
    }
}