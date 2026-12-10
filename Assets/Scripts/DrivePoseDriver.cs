using UnityEngine;

[RequireComponent(typeof(Animator))]
public class DrivePoseDriver : MonoBehaviour
{
    static readonly int PitchInput = Animator.StringToHash("PitchInput");
    CarController player;
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        player = GetComponentInParent<CarController>();
    }

    void Update()
    {
        if (player == null || !GameManager.Instance.IsRunning)
            return;
        float pitch = 0f;
        if (player.Braking && player.SpeedKph > 5f)
            pitch = 1f;
        else if (!player.Braking && player.Throttle > 0f && player.SpeedKph < 45f)
            pitch = -1f;
        animator.SetFloat(PitchInput, pitch, 0.10f, Time.deltaTime);
    }
}
