using UnityEngine;

public class CarWheel : MonoBehaviour
{
    [SerializeField] Transform model;
    [Header("Suspension")]
    [SerializeField] float springForce;
    [SerializeField] float dampingForce;
    [Header("Steering")]
    [SerializeField][Range(0, 1)] float gripFactor;
    [SerializeField] float mass;

    float distance;
    CarController controller;

    void Awake()
    {
        var originPosition = transform.localPosition;
        distance = Mathf.Abs(originPosition.y) * 2;
    }

    void Start()
    {
        controller = GetComponentInParent<CarController>();
    }

    public bool IsGrounded(out RaycastHit hit)
    {
        return Physics.Raycast(transform.position, -transform.up, out hit, distance);
    }

    public void HandleUpdate(float accelleration)
    {
        if (IsGrounded(out RaycastHit hit))
        {
            CalculateSpringForce(hit);
            CalculateSteerForce();
            CalculateAccelleration(accelleration);
        }
    }

    public void Rotate(Quaternion rotation)
    {
        transform.localRotation = rotation;
        model.localRotation = rotation;
    }

    void CalculateSpringForce(RaycastHit hit)
    {
        //up direction
        Vector3 springDir = transform.up;
        //current velocity
        Vector3 tireWorldVel = controller.Rigidbody.GetPointVelocity(transform.position);

        //offset from the raycast
        float offset = transform.localPosition.y - hit.distance;

        //calculating the velocity along the spring direction
        float vel = Vector3.Dot(springDir, tireWorldVel);
        float force = (springForce * offset) - (dampingForce * vel);


        Vector3 springVector = transform.up * force;

        controller.Rigidbody.AddForceAtPosition(springVector, transform.position);
        model.position = transform.position - Vector3.down * offset;
    }

    void CalculateSteerForce()
    {
        //up direction
        Vector3 steeringDir = transform.right;
        //current velocity
        Vector3 tireWorldVel = controller.Rigidbody.GetPointVelocity(transform.position);

        //current steering velocity
        float steeringVel = Vector3.Dot(steeringDir, tireWorldVel);

        float desiredVelChange = -steeringVel * gripFactor;
        float desiderAccel = desiredVelChange / Time.fixedDeltaTime;

        float tireMass = controller.Rigidbody.mass / 4;
        controller.Rigidbody.AddForceAtPosition(desiderAccel * tireMass * steeringDir, transform.position);
    }

    void CalculateAccelleration(float accelleration)
    {
        Vector3 accelDir = transform.forward;

        if (Mathf.Abs(accelleration) > Mathf.Epsilon)
        {
            float carSpeed = Vector3.Dot(controller.transform.forward, controller.Rigidbody.linearVelocity);

            float normalizedSpeed = Mathf.Clamp01(Mathf.Abs(carSpeed) / controller.MaxSpeed);
            float availableTorque = (1 - normalizedSpeed) * accelleration;

            controller.Rigidbody.AddForceAtPosition(accelDir * availableTorque, transform.position);
        }
        else
        {
            float carVel = Vector3.Dot(controller.transform.forward, controller.Rigidbody.linearVelocity);

            float desiredVelChange = -carVel * 0.1f;
            float desiderAccel = desiredVelChange / Time.fixedDeltaTime;

            float tireMass = controller.Rigidbody.mass / 4;
            controller.Rigidbody.AddForceAtPosition(desiderAccel * tireMass * accelDir, transform.position);
        }
    }
}
