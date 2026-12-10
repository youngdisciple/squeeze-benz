using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialController : MonoBehaviour
{
    enum Lesson { Controls, Score, Police, Crash }
    static Lesson lesson;
    public static TutorialController Instance { get; private set; }

    [SerializeField] CarController player;
    [SerializeField] ScoreManager score;
    [SerializeField] TrafficCar closeCallCar;
    [SerializeField] GameObject pursuitCar, crashHazard;
    [SerializeField] TMP_Text prompt;
    [SerializeField] GameObject nextPanel, completePanel;

    bool accelerated, steered, braked, looked;

    public static void ResetLessons() => lesson = Lesson.Controls;

    public static void AdvanceLesson()
    {
        if (lesson != Lesson.Crash) lesson++;
    }

    void Awake() => Instance = this;

    void Start()
    {
        pursuitCar.SetActive(lesson == Lesson.Police);
        crashHazard.SetActive(lesson == Lesson.Crash);
        if (lesson == Lesson.Score)
            closeCallCar.Place(closeCallCar.transform.position, 0f);

        nextPanel.SetActive(false);
        completePanel.SetActive(false);
        prompt.text = lesson switch
        {
            Lesson.Controls => "1/4 W accelerate, A/D steer, S brake, C look behind",
            Lesson.Score => "2/4 Follow the guide. Pass close above 50 km/h.",
            Lesson.Police => "3/4 Pass the patrol above 65 km/h. Pull away.",
            Lesson.Crash => "4/4 Drive into the obstacle to see how a run ends.",
            _ => ""
        };
    }

    void Update()
    {
        if (!GameManager.Instance.IsRunning) return;

        switch (lesson)
        {
            case Lesson.Controls:
                accelerated |= player.Throttle > 0f && player.SpeedKph > 10f;
                steered |= Mathf.Abs(player.Steering) > 0.3f && player.SpeedKph > 5f;
                braked |= player.Braking && player.SpeedKph > 5f;
                if (accelerated && steered && braked && looked)
                    CompleteLesson("Controls complete");
                // Let the follow camera respond to C in LateUpdate before freezing the run.
                looked |= Input.GetKey(KeyCode.C);
                break;
            case Lesson.Score:
                if (score.NearMisses > 0 && score.Multiplier > 1f)
                    CompleteLesson("Close call +75. Speed raises the multiplier.");
                break;
            case Lesson.Police:
                if (score.Escapes > 0)
                    CompleteLesson("Police escaped +500");
                break;
        }
    }

    void CompleteLesson(string message)
    {
        GameManager.Instance.StopPracticeAttempt();
        prompt.text = message;
        nextPanel.SetActive(true);
    }

    public void HandleCrash()
    {
        if (lesson != Lesson.Crash)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("TutorialScene");
            return;
        }

        prompt.text = "One crash ends a run. Practice complete.";
        completePanel.SetActive(true);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
