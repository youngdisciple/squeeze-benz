using UnityEngine;

public class DrivingParticles : MonoBehaviour
{
    [SerializeField] CarController player;
    [SerializeField] ParticleSystem brakeDust;
    [SerializeField] ParticleSystem closeCallBurst;
    [SerializeField] ParticleSystem escapeBurst;

    ScoreManager score;
    float nextDust;

    void Start()
    {
        score = ScoreManager.Instance;
        if (score == null) return;

        score.CloseCallAwarded += OnCloseCall;
        score.PoliceEscapeAwarded += OnEscape;
    }

    void Update()
    {
        if (!GameManager.Instance.IsRunning || !player.Braking || player.SpeedKph < 35f ||
            Time.time < nextDust)
            return;

        nextDust = Time.time + 0.14f;
        SpawnAt(brakeDust, new Vector3(-0.79f, -0.38f, -1.48f));
        SpawnAt(brakeDust, new Vector3(0.79f, -0.38f, -1.48f));
    }

    void OnCloseCall()
    {
        SpawnAt(closeCallBurst, new Vector3(0f, 0.36f, -2.18f));
    }

    void OnEscape()
    {
        SpawnAt(escapeBurst, new Vector3(0f, 0.48f, -2.18f));
    }

    void SpawnAt(ParticleSystem prefab, Vector3 offset)
    {
        Vector3 point = player.transform.TransformPoint(offset);
        Instantiate(prefab, point, Quaternion.identity);
    }

    void OnDestroy()
    {
        if (score == null) return;

        score.CloseCallAwarded -= OnCloseCall;
        score.PoliceEscapeAwarded -= OnEscape;
    }
}
