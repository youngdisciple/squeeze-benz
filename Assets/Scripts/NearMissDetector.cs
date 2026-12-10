using System.Collections.Generic;
using UnityEngine;

public class NearMissDetector : MonoBehaviour
{
    [SerializeField] CarController player;
    [SerializeField] TrafficSpawner traffic;
    [SerializeField] TrafficCar[] practiceCars = System.Array.Empty<TrafficCar>();

    void Update()
    {
        GameManager game = GameManager.Instance;
        if (!game.IsRunning) return;

        IReadOnlyList<TrafficCar> cars = traffic != null ? traffic.ActiveCars : practiceCars;
        float minimumSpeed = game.IsPractice ? game.MinimumSpeed : 45f;
        foreach (TrafficCar car in cars)
        {
            if (car == null || !car.isActiveAndEnabled || car.Passed) continue;
            float gap = car.Body.position.z - player.Body.position.z;
            if (Mathf.Abs(gap) < 5.5f)
                car.ClosestLateral = Mathf.Min(car.ClosestLateral,
                    Mathf.Abs(car.Body.position.x - player.Body.position.x));

            if (gap < -5.5f)
            {
                car.Passed = true;
                if (car.ClosestLateral > 1.9f && car.ClosestLateral < 2.9f &&
                    player.SpeedKph > minimumSpeed)
                    ScoreManager.Instance.AddNearMiss();
            }
        }
    }
}
