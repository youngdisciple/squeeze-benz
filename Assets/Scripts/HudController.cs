using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    [SerializeField] CarController player;
    [SerializeField] PoliceController police;
    [SerializeField] TMP_Text speedText, scoreText, bestText;
    [SerializeField] TMP_Text statusText, chaseText, noticeText, rewardText;
    [SerializeField] GameObject policePanel, chaseStrip, noticePanel, pausePanel;
    [SerializeField] Image multiplierFill;

    void Update()
    {
        GameManager game = GameManager.Instance;
        ScoreManager score = ScoreManager.Instance;
        pausePanel.SetActive(game.IsPaused);
        if (game.IsPractice)
        {
            speedText.text = $"{player.SpeedKph:0} km/h";
            scoreText.text = $"Score {score.Score} / {score.Multiplier:0.0}x";
            statusText.text = $"Minimum {game.MinimumSpeed:0} km/h\n{game.PoliceStatus}";
            noticeText.text = game.IsPaused ? "" :
                string.IsNullOrEmpty(game.RewardMessage) ? game.Notice : game.RewardMessage;
            return;
        }

        float speed = player.SpeedKph;
        bool belowMinimum = speed < game.MinimumSpeed;
        scoreText.text = $"<color=#00F0FF>Score {score.Score:N0}</color>\n" +
            $"<color=#FFE600>×{score.Multiplier:0.0} multiplier</color>";
        multiplierFill.fillAmount = Mathf.InverseLerp(1f, 5f, score.Multiplier);
        bestText.text = $"<color=#FF7AD9>Best {game.BestScore:N0}</color>\n" +
            $"Dist {score.Distance / 1000f:0.0} km";
        speedText.text = $"<size=100>{speed:0}</size>\n" +
            "<color=#00F0FF>km/h</color>\n" +
            $"<color=#FFE600>Min {game.MinimumSpeed:0}</color>" +
            (belowMinimum ? "\n<color=#FFE600>BELOW MIN</color>" : "");
        bool hasPolice = police != null && police.isActiveAndEnabled;
        bool chasing = hasPolice && police.State == PoliceController.PoliceState.Chase;
        policePanel.SetActive(hasPolice);
        chaseStrip.SetActive(chasing);
        if (hasPolice)
            statusText.text = $"Speed limit {police.SpeedLimitKph:0}";
        if (chasing)
            chaseText.text = $"Police chase! Lead {police.LeadMetres:0} m" +
            $" | Escape {police.EscapeElapsed:0.0}/{police.EscapeSeconds:0.0} s";
        noticeText.text = game.IsPaused ? "" : game.Notice;
        noticePanel.SetActive(noticeText.text.Length > 0);
        rewardText.text = game.IsPaused ? "" : game.RewardMessage;
    }
}
