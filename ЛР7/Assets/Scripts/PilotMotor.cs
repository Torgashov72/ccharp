using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TrainingTrack7
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PilotMotor : MonoBehaviour
    {
        [SerializeField] private LevelController level;
        [SerializeField] private float maximumSpeed = 5f; // Метры в секунду.
        [SerializeField] private float acceleration = 15f; // Метры в секунду за секунду.
        private Rigidbody body;
        private Vector2 move;
        public event Action BarrierHit;
        public Vector2 Move { get { return move; } }
        public float HorizontalSpeed
        {
            get
            {
                if (body == null) return 0f;
                Vector3 v = body.linearVelocity;
                return new Vector2(v.x, v.z).magnitude;
            }
        }

        private void Awake() { body = GetComponent<Rigidbody>(); }
        private void Update()
        {
            move = level != null && level.CanMove ? ReadMoveInput() : Vector2.zero;
        }

        private Vector2 ReadMoveInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return Vector2.zero;

            float x = 0f;
            float z = 0f;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) z -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) z += 1f;

            Vector2 input = new Vector2(x, z);
            return Vector2.ClampMagnitude(input, 1f);
        }

        private void FixedUpdate()
        {
            if (body == null || level == null || !level.CanMove) return;
            ApplyMovement(move);
        }

        private void ApplyMovement(Vector2 direction)
        {
            if (body == null) return;

            float targetSpeedX = direction.x * maximumSpeed;
            float targetSpeedZ = direction.y * maximumSpeed;

            Vector3 currentVel = body.linearVelocity;
            Vector3 horizontalVel = new Vector3(currentVel.x, 0f, currentVel.z);
            Vector3 targetVel = new Vector3(targetSpeedX, 0f, targetSpeedZ);

            Vector3 velDiff = targetVel - horizontalVel;
            Vector3 requiredAccel = velDiff / Time.fixedDeltaTime;

            if (requiredAccel.magnitude > acceleration)
            {
                requiredAccel = requiredAccel.normalized * acceleration;
            }

            body.AddForce(requiredAccel, ForceMode.Acceleration);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (level == null || !level.CanMove) return;

            Barrier barrier = collision.collider.GetComponentInParent<Barrier>();
            if (barrier != null)
            {
                BarrierHit?.Invoke();
            }
        }

        public void StopMotion()
        {
            move = Vector2.zero;
            if (body == null) return;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        private void OnApplicationFocus(bool focused) { if (!focused) move = Vector2.zero; }
        private void OnDisable() { move = Vector2.zero; }
    }
}
