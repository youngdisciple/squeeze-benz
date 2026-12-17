using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on a root GameObject named GameManager.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsPractice { get; private set; }
    public bool IsRunning => runActive && !IsPaused;
    public int StageIndex { get; private set; }
    public float MinimumSpeed { get; private set; } = 50f;
    public string PoliceStatus { get; set; } = "No patrol";
    public bool IsChasing { get; set; }
    public string Notice => Time.time < noticeUntil ? notice : "";

    public event Action Crashed;
    public event Action BonusAwarded;

    bool runActive;
    string notice;
    float noticeUntil;
    string rewardMessage;
    float rewardUntil;
    public string RewardMessage => Time.time < rewardUntil ? rewardMessage : "";

    // Result - session properties
    public int FinalScore { get; private set; }
    public float FinalDistance { get; private set; }
    public float FinalTopSpeed { get; private set; }
    public int FinalNearMisses { get; private set; }
    public int FinalEscapes { get; private set; }
    public int MoneyEarned { get; private set; }
    public int Wallet { get; private set; }
    public int BestScore { get; private set; }


    //garage - upgrades
    
    bool[] owned;
    bool[] upgraded;
    public int SelectedCar { get; private set; }
    public int CarCount => cars.Length;
    public CarProfile GetCar(int i) => cars[i];
    public bool Owns(int i) => owned[i];
    public bool HasUpgrade(int i) => upgraded[i];
    public bool CanBuy(int i) => !owned[i] && Wallet >= cars[i].price;
    public bool CanUpgrade(int i) => owned[i] && !upgraded[i] && Wallet >= 100;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        owned = new bool[cars.Length];
        upgraded = new bool[cars.Length];
        owned[0] = true;
        SelectedCar = 0;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1;
        IsPractice = scene.name == "TutorialScene";
        runActive = scene.name == "GameScene" || IsPractice;
        if (!IsPractice) TutorialController.ResetLessons();
        IsPaused = false;
        StageIndex = 0;
        MinimumSpeed = 50;
        PoliceStatus = "No patrol";
        IsChasing = false;
        noticeUntil = 0;
        rewardUntil = 0;
    }

    void Update()
    {
        if (runActive && Input.GetKeyDown(KeyCode.Escape)) TogglePause();
    }

    public void TogglePause()
    {
        if (!runActive) return;
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0 : 1;
    }

    public void StopPracticeAttempt()
    {
        if (!IsPractice) return;
        runActive = false;
        IsPaused = false;
        Time.timeScale = 0;
    }

    public void SetStage(int stage, float minimum)
    {
        if (stage != StageIndex) Notify("Section " + (stage + 1));
        StageIndex = stage;
        MinimumSpeed = minimum;
    }

    public void Notify(string text)
    {
        notice = text;
        noticeUntil = Time.time + 3;
        Debug.Log(text);
    }

    public void RewardNotice(string text)
    {
        rewardMessage = text;
        rewardUntil = Time.time + 3f;
        BonusAwarded?.Invoke();
    }

    public void Crash()
    {
        if (!IsRunning) return;
        if (IsPractice)
        {
            StopPracticeAttempt();
            Crashed?.Invoke();
            TutorialController.Instance.HandleCrash();
            return;
        }

        ScoreManager score = ScoreManager.Instance;
        if (score != null) score.SampleDistance();
        runActive = false; // Prevent a second crash from paying again.
        if (score != null)
        {
            FinalScore = score.Score;
            FinalDistance = score.Distance;
            FinalTopSpeed = score.TopSpeed;
            FinalNearMisses = score.NearMisses;
            FinalEscapes = score.Escapes;
        }
        else
        {
            FinalScore = FinalNearMisses = FinalEscapes = 0;
            FinalDistance = FinalTopSpeed = 0;
        }
        
        MoneyEarned = Mathf.FloorToInt(FinalScore / 20f);
        Wallet += MoneyEarned;
        BestScore = Mathf.Max(BestScore, FinalScore);
        Crashed?.Invoke();
        Time.timeScale = 1;
        SceneManager.LoadScene("EndScene");
    }

    [ContextMenu("RestartRun")]
    public void RestartRun()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("GameScene");
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
        Time.timeScale = 1;
    }

    // Lab 10: nine GDD profiles. GameManager.prefab holds the real values (and visual prefabs);
    // these defaults only matter if a scene uses a GameManager without the prefab.
    [SerializeField] CarProfile[] cars =
    {
        new CarProfile { name = "Rustbucket", price = 0, speed = 4, acceleration = 4, handling = 1, braking = 2, traction = 2 },
        new CarProfile { name = "Bodega", price = 180, speed = 2, acceleration = 2, handling = 5, braking = 2, traction = 2 },
        new CarProfile { name = "Bandwagon", price = 260, speed = 3, acceleration = 1, handling = 2, braking = 5, traction = 4 },
        new CarProfile { name = "Neon", price = 380, speed = 4, acceleration = 4, handling = 3, braking = 3, traction = 3 },
        new CarProfile { name = "Viper", price = 480, speed = 4, acceleration = 5, handling = 3, braking = 2, traction = 3 },
        new CarProfile { name = "Staticdrift", price = 600, speed = 3, acceleration = 3, handling = 5, braking = 3, traction = 5 },
        new CarProfile { name = "Nightshift", price = 740, speed = 4, acceleration = 3, handling = 4, braking = 5, traction = 4 },
        new CarProfile { name = "Chromehearts", price = 900, speed = 5, acceleration = 5, handling = 4, braking = 4, traction = 4 },
        new CarProfile { name = "Squeezebenz", price = 1200, speed = 5, acceleration = 5, handling = 5, braking = 5, traction = 5 }
    };

    public void BuyCar(int i)
    {
        if (!CanBuy(i)) { Notify("Already owned or insufficient funds."); return; }
            Wallet -= cars[i].price;
            owned[i] = true;
            Notify("Purchased " + cars[i].name);
    }
    public void SelectCar(int i)
    {
        if (!owned[i]) { Notify("Buy the car first."); return; }
            SelectedCar = i;
            Notify("Selected " + cars[i].name);
    }
    public void UpgradeCar(int i)
    {
        if (!CanUpgrade(i)) { Notify("Upgrade unavailable or insufficient funds."); return; }
            Wallet -= 100;
            upgraded[i] = true;
            Notify("Acceleration upgraded by 20%.");
    }
    public void ApplySelectedCar(CarController player)
    {
        ApplyCar(player, SelectedCar, true);
    }

    public void ApplyCar(CarController player, int index, bool useUpgrade)
    {
        CarProfile car = cars[index];
        float acceleration = 3 + car.acceleration * 1.5f;
        if (useUpgrade && upgraded[index]) acceleration *= 1.2f;
        player.Configure(110 + car.speed * 24, acceleration,
            car.handling, 6 + car.braking * 2, 2 + car.traction * 1.1f);
        player.SetVisual(car.visualPrefab);
    }
}