using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class CarController : MonoBehaviour
{
    const float KphPerMetrePerSecond = 3.6f;
    const float CoastingDeceleration = 1.2f;
    const float AccelerationFractionNearTopSpeed = 0.5f;
    const float FullSteeringSpeedMps = 12f;
    const float MinimumYawReferenceSpeedMps = 12f;
    const float LateralResponseScale = 0.5f;

    [SerializeField] float topSpeedKph = 180;
    [SerializeField] float acceleration = 8;
    [SerializeField] float brakeStrength = 10;
    [SerializeField] float lateralSpeed = 6;
    [SerializeField] float grip = 5;

    public Rigidbody Body { get; private set; }
    public float SpeedKph => Mathf.Max(0, Body.linearVelocity.z) * KphPerMetrePerSecond;
    public float Steering { get; private set; }
    public float Throttle { get; private set; }
    public bool Braking { get; private set; }

    void Start()
    {
        GameManager game = GameManager.Instance;
        if (game.IsPractice) game.ApplyCar(this, 0, false);
        else game.ApplySelectedCar(this);
    }

    void Awake()
    {
        Body = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!GameManager.Instance.IsRunning) return;
        Throttle = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) ? 1 : 0;
        Braking = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        Steering = Mathf.MoveTowards(Steering, Input.GetAxisRaw("Horizontal"), 5 * Time.deltaTime);
    }

    void FixedUpdate()
    {
        if (!GameManager.Instance.IsRunning) return;
        MoveVehicle(Throttle > 0f, Braking, Steering);
    }

    // Logic from Lab8
    void MoveVehicle(bool accelerate, bool brake, float turnInput)
    {
        float accelInput = (accelerate ? 1f : 0f) - (brake ? 1f : 0f);
        float step = Time.fixedDeltaTime;
        Vector3 velocity = Body.linearVelocity;

        float maxSpeed = Mathf.Max(0f, topSpeedKph / KphPerMetrePerSecond);
        float accelPower = acceleration;
        float currentSpeed = Mathf.Clamp(velocity.z, 0f, maxSpeed);
        float accelRampT = maxSpeed > 0f ? currentSpeed / maxSpeed : 0f;
        float accelRamp = Mathf.Lerp(1f, AccelerationFractionNearTopSpeed, accelRampT * accelRampT);
        bool isBraking = brake;
        float finalAcceleration = accelPower * accelRamp;

        float forwardSpeed = currentSpeed;
        if (isBraking || accelInput == 0f)
        {
            float deceleration = isBraking ? brakeStrength : CoastingDeceleration;
            forwardSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * step);
        }
        else if (currentSpeed < maxSpeed)
        {
            forwardSpeed = Mathf.Min(maxSpeed, currentSpeed + finalAcceleration * step);
        }

        float steeringStrength = Mathf.Clamp01(forwardSpeed / FullSteeringSpeedMps);
        float targetSidewaysSpeed = turnInput * lateralSpeed * steeringStrength;
        float sidewaysAcceleration = lateralSpeed * grip * LateralResponseScale;
        float sidewaysSpeed = Mathf.MoveTowards(velocity.x, targetSidewaysSpeed, sidewaysAcceleration * step);
        Vector3 newVelocity = new Vector3(sidewaysSpeed, 0f, forwardSpeed);
        Body.linearVelocity = newVelocity;

        float yawReferenceSpeed = Mathf.Max(MinimumYawReferenceSpeedMps, forwardSpeed);
        float yaw = Mathf.Atan2(sidewaysSpeed, yawReferenceSpeed) * Mathf.Rad2Deg;
        Body.MoveRotation(Quaternion.Euler(0f, yaw, 0f));
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Hazard")) GameManager.Instance.Crash();
    }

    public void Configure(float topKph, float accel, float handling, float braking, float traction)
    {
        topSpeedKph = topKph;
        acceleration = accel;
        lateralSpeed = 5 + handling;
        brakeStrength = braking;
        grip = traction;
    }

    [SerializeField] Transform visualRoot;
    [SerializeField] VehicleFeedback feedback;

    public void SetVisual(CarVisual prefab)
    {
        if (prefab == null) return;
        CarVisual visual = Instantiate(prefab, visualRoot, false);
        feedback.Bind(visual);
    }
}
