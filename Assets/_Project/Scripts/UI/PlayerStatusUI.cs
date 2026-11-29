using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusUI : MonoBehaviour
{
    [Header("Player Slots")]
    [SerializeField] private Image[] playerBackgrounds;
    [SerializeField] private TMP_Text[] playerNames;

    [Header("Prison Timers")]
    [SerializeField] private TMP_Text[] prisonTimers;

    [SerializeField] private Color timerNormalColor = Color.white;
    [SerializeField] private Color timerWarningColor = Color.red;
    [SerializeField] private float timerWarningSeconds = 10f;

    [Header("Role Colors")]
    [SerializeField] private Color runnerColor =
        new Color32(195, 73, 73, 255);

    [SerializeField] private Color chaserColor =
        new Color32(50, 131, 77, 255);

    [SerializeField] private Color jailColor =
        new Color32(116, 119, 128, 255);

    [SerializeField] private Color waitingColor =
        new Color32(60, 60, 60, 255);

    private void Update()
    {
        if (playerBackgrounds == null ||
            playerNames == null)
            return;

        NetworkPlayer[] players =
            FindObjectsByType<NetworkPlayer>(
                FindObjectsSortMode.None
            )
            .OrderBy(p => p.netId)
            .ToArray();

        int slotCount = Mathf.Min(
            playerBackgrounds.Length,
            playerNames.Length
        );

        for (int i = 0; i < slotCount; i++)
        {
            Image background = playerBackgrounds[i];
            TMP_Text nameText = playerNames[i];

            TMP_Text timerText = prisonTimers != null && i < prisonTimers.Length ? prisonTimers[i] : null;

            // 감금 상태인 경우에만 아래에서 다시 표시한다.
            if (timerText != null)
            {
                timerText.text = "";
                timerText.gameObject.SetActive(false);
            }

            if (background == null || nameText == null)
                continue;

            if (GameStateManager.Instance == null ||
                i >= players.Length)
            {
                nameText.text = "Waiting...";
                background.color = waitingColor;
                continue;
            }

            NetworkPlayer player = players[i];

            PlayerRoleSync roleSync =
                player.GetComponent<PlayerRoleSync>();

            nameText.text =
                string.IsNullOrWhiteSpace(player.SteamName)
                    ? "Connecting..."
                    : player.SteamName;

            if (roleSync == null)
            {
                background.color = waitingColor;
                continue;
            }

            if (roleSync.IsJailed)
            {
                background.color = jailColor;

                PlayerPrison playerPrison =
                    player.GetComponent<PlayerPrison>();

                NetworkPrison prison = playerPrison != null
                    ? playerPrison.GetCurrentPrison()
                    : null;

                GameStateManager game = GameStateManager.Instance;

                // 감옥 위 타이머와 동일하게 착지 후부터 표시한다.
                if (timerText != null &&
                    prison != null &&
                    !prison.IsDropping &&
                    game != null &&
                    game.CurrentPhase == GamePhase.Playing)
                {
                    double remaining = prison.RemainingTime;

                    timerText.text =
                        Mathf.CeilToInt((float)remaining).ToString();

                    timerText.color = remaining <= timerWarningSeconds
                        ? timerWarningColor
                        : timerNormalColor;

                    timerText.gameObject.SetActive(true);
                }
            }
            else if (roleSync.IsChaser)
            {
                background.color = chaserColor;
            }
            else
            {
                background.color = runnerColor;
            }
        }
    }
}