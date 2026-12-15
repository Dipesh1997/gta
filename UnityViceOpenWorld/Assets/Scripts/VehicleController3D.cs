using UnityEngine;

namespace GTASix.OpenWorld
{
    public enum UnityVehicleKind { Car, Bike, Helicopter, Plane, Speedboat }

    public class VehicleController3D : MonoBehaviour
    {
        public UnityVehicleKind kind = UnityVehicleKind.Car;
        public float maxSpeed = 32f;
        public float accel = 18f;
        public float turnSpeed = 95f;
        public float health = 150f;
        public Transform mainRotor;

        [HideInInspector] public float gasInput;
        [HideInInspector] public float brakeInput;
        [HideInInspector] public float steerInput;
        [HideInInspector] public float ascendInput;
        [HideInInspector] public bool hasDriver;

        private Rigidbody rb;
        private float currentSpeed;

        void Awake()
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.mass = kind == UnityVehicleKind.Bike ? 220f : 1200f;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        void FixedUpdate()
        {
            if (!hasDriver) return;

            if (kind == UnityVehicleKind.Helicopter || kind == UnityVehicleKind.Plane)
            {
                rb.useGravity = false;
                if (mainRotor != null) mainRotor.Rotate(Vector3.up, 720f * Time.fixedDeltaTime);
                Vector3 vel = transform.forward * (gasInput * maxSpeed) + Vector3.up * (ascendInput * 12f);
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, vel, Time.fixedDeltaTime * 3f);
                transform.Rotate(Vector3.up, steerInput * turnSpeed * Time.fixedDeltaTime);
                return;
            }

            float throttle = gasInput - brakeInput;
            currentSpeed = Mathf.Clamp(currentSpeed + throttle * accel * Time.fixedDeltaTime, -maxSpeed * 0.4f, maxSpeed);
            if (Mathf.Abs(throttle) < 0.05f) currentSpeed = Mathf.Lerp(currentSpeed, 0f, Time.fixedDeltaTime * 2f);

            rb.MovePosition(rb.position + transform.forward * (currentSpeed * Time.fixedDeltaTime));
            if (Mathf.Abs(currentSpeed) > 0.5f)
            {
                float dir = currentSpeed >= 0f ? 1f : -1f;
                transform.Rotate(Vector3.up, steerInput * turnSpeed * dir * Time.fixedDeltaTime);
            }
        }

        void OnCollisionEnter(Collision col)
        {
            float impact = col.relativeVelocity.magnitude;
            if (impact > 8f) health -= impact * 2.5f;
        }
    }
}
