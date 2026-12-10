
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameAudio : MonoBehaviour
{
    [SerializeField] AudioSource engine, siren, effects;
    [SerializeField] AudioClip horn, impact, reward;

    GameManager game;
    CarController player;
    bool enginePaused, sirenPaused;
    float nextHorn;

    void Start()
    {
        game = GetComponent<GameManager>();

        if (game == null || game != GameManager.Instance)
        {
            enabled = false;
            return;
        }

        game.Crashed += PlayImpact;
        game.BonusAwarded += PlayReward;
        SceneManager.sceneLoaded += SceneChanged;

        FindPlayer();
    }

    void FindPlayer()
    {
        player = FindAnyObjectByType<CarController>();
    }

    void SceneChanged(Scene scene, LoadSceneMode mode)
    {
        engine.Stop();
        siren.Stop();

        enginePaused = sirenPaused = false;
        nextHorn = 0f;

        FindPlayer();
    }

    void Update()
    {
        bool driving = game.IsRunning && player != null;
        bool paused = game.IsPaused && player != null;

        if (driving)
        {
            float speed = Mathf.InverseLerp(
                0f, 200f, player.SpeedKph);

            float pitch = Mathf.Lerp(
                0.80f, 1.55f, speed) + player.Throttle * 0.10f;

            float volume = Mathf.Lerp(
                0.18f, 0.36f, speed);

            engine.pitch = Mathf.MoveTowards(
                engine.pitch, pitch, 2.5f * Time.deltaTime);

            engine.volume = Mathf.MoveTowards(
                engine.volume, volume, Time.deltaTime);
        }

        UpdateLoop(engine, driving, paused, ref enginePaused);

        UpdateLoop(siren, driving && game.IsChasing,
            paused, ref sirenPaused);

        if (paused) effects.Stop();

        if (!driving || !Input.GetKeyDown(KeyCode.H)
            || Time.time < nextHorn) return;

        nextHorn = Time.time + 0.4f;
        effects.PlayOneShot(horn, 0.45f);
    }

    static void UpdateLoop(AudioSource source,
        bool shouldPlay, bool paused, ref bool pausedByGame)
    {
        if (paused)
        {
            if (source.isPlaying)
            {
                source.Pause();
                pausedByGame = true;
            }

            return;
        }

        if (!shouldPlay)
        {
            if (source.isPlaying || pausedByGame)
                source.Stop();
        }
        else if (pausedByGame)
            source.UnPause();
        else if (!source.isPlaying)
            source.Play();

        pausedByGame = false;
    }

    void PlayImpact()
    {
        effects.PlayOneShot(impact, 0.80f);
    }

    void PlayReward()
    {
        effects.PlayOneShot(reward, 0.50f);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= SceneChanged;

        if (game == null) return;

        game.Crashed -= PlayImpact;
        game.BonusAwarded -= PlayReward;
    }
}
