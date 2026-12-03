using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour, IController
{
    [SerializeField] float maxSpeed = 10f;
    [SerializeField] float acceleration = 1f;
    [SerializeField] float turnSpeed = 1f;
    [SerializeField] float turnAngle = 45f;

    [SerializeField] CarWheel[] turnWheels;

    CarWheel[] wheels;
    public Rigidbody Rigidbody { get; private set; }
    public float SpeedMultiplier { get; set; } = 1f;


    public bool WorldSpace => false;
    Vector2 _movement;
    public Vector2 Movement
    {
        get { return _movement; }
        set
        {
            _movement = new Vector2(Mathf.Clamp(value.x, -1, 1), Mathf.Clamp(value.y, -1, 1));
            HandleHorizontalInput(_movement.x);
        }
    }

    public float Accelleration => Movement.y * acceleration;
    public float HorizontalInput => Movement.x;

    public float MaxSpeed => maxSpeed;
    public bool IsGrounded => wheels.All(w => w.IsGrounded(out _));

    private void Awake()
    {
        Rigidbody = GetComponent<Rigidbody>();
        Rigidbody.maxAngularVelocity = Mathf.PI;
        wheels = GetComponentsInChildren<CarWheel>();
    }

    void HandleHorizontalInput(float input)
    {
        foreach (var wheel in turnWheels)
        {
            float targetAngle = input * turnAngle;
            wheel.Rotate(Quaternion.Lerp(wheel.transform.localRotation, Quaternion.Euler(0, targetAngle, 0), turnSpeed * Time.fixedDeltaTime));
        }
    }

    float _topDownCounter;
    private void FixedUpdate()
    {
        if (Vector3.Dot(transform.up, Vector3.down) > 0.8f && Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 1))
        {
            _topDownCounter -= Time.fixedDeltaTime;
        }
        else
        {
            _topDownCounter = 3;
        }

        if (_topDownCounter < 0)
        {
            transform.position += Vector3.up * 2;
            transform.rotation = Quaternion.LookRotation(transform.forward, Vector3.up);
            return;
        }

        foreach (var wheel in wheels)
        {
            wheel.HandleUpdate(Accelleration);
        }
    }

    public void SetPosition(Vector3 position)
    {
        Rigidbody.isKinematic = true;
        transform.position = position;
        Rigidbody.isKinematic = false;

    }
}
