using UnityEngine;

namespace GTASix.OpenWorld
{
    public class PlayerController3D : MonoBehaviour
    {
        [Header("Movement & Swimming")]
        public float walkSpeed = 6.5f;
        public float sprintSpeed = 10.5f;
        public float swimSpeed = 4.2f;
        public float waterLevelY = 0.0f;

        [Header("Health & Combat")]
        public float health = 100f;
        public float armor = 50f;
        public int cash = 500;
        public float punchRange = 2.2f;
        public float fireCooldown = 0.25f;

        [Header("Camera Orbit")]
        public Transform cameraTransform;
        public float cameraDistance = 6.5f;
        public float cameraHeight = 2.4f;
        public LayerMask buildingMask;

        [HideInInspector] public Vector2 moveInput;
        [HideInInspector] public bool isSprinting;
        [HideInInspector] public bool isSwimming;
        [HideInInspector] public VehicleController3D currentVehicle;

        private float yaw;
        private float pitch = 18f;
        private float fireTimer;
        private CharacterController cc;

        void Awake()
        {
            cc = gameObject.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.38f;
            cc.center = new Vector3(0f, 0.9f, 0f);
        }

        void Update()
        {
            if (fireTimer > 0f) fireTimer -= Time.deltaTime;

            if (currentVehicle != null)
            {
                transform.position = currentVehicle.transform.position;
                UpdateThirdPersonCamera(currentVehicle.transform.position + Vector3.up * 1.4f, 8.5f);
                return;
            }

            isSwimming = transform.position.y <= waterLevelY + 0.1f;
            float speed = isSwimming ? swimSpeed : (isSprinting ? sprintSpeed : walkSpeed);

            Vector3 camFwd = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            Vector3 camRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
            Vector3 move = (camFwd * moveInput.y + camRight * moveInput.x);

            if (move.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), Time.deltaTime * 10f);
            }

            Vector3 velocity = move * speed;
            velocity.y = isSwimming ? 0f : -9.81f;
            cc.Move(velocity * Time.deltaTime);

            UpdateThirdPersonCamera(transform.position + Vector3.up * cameraHeight, cameraDistance);
        }

        public void OrbitCamera(Vector2 delta)
        {
            yaw += delta.x * 0.25f;
            pitch = Mathf.Clamp(pitch - delta.y * 0.18f, 5f, 55f);
        }

        private void UpdateThirdPersonCamera(Vector3 target, float dist)
        {
            if (cameraTransform == null) return;
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 dir = rot * Vector3.back;
            if (Physics.Raycast(target, dir, out RaycastHit hit, dist, buildingMask))
            {
                dist = Mathf.Max(1.8f, hit.distance - 0.4f);
            }
            cameraTransform.position = target + dir * dist;
            cameraTransform.LookAt(target + rot * Vector3.forward * 2f);
        }

        public void FireWeapon()
        {
            if (fireTimer > 0f || isSwimming || currentVehicle != null) return;
            fireTimer = fireCooldown;
            if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, 120f))
            {
                var prop = hit.collider.GetComponent<DestructibleProp>();
                if (prop != null) prop.TakeDamage(35f);
            }
        }
    }
}
