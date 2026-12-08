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

        //private Vector2 ReadMoveInput()
        //{
        //    // TODO: считайте клавиши, сложите направления и ограничьте длину единицей.
        //    return Vector2.zero;
        //}

        private Vector2 ReadMoveInput()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return Vector2.zero;

            float x = 0f;
            float z = 0f;

            // Оси X (A/D или стрелки)
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;

            // Оси Z (S/W или стрелки)
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) z -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) z += 1f;

            Vector2 input = new Vector2(x, z);
            return Vector2.ClampMagnitude(input, 1f); // Ограничение для диагонали
        }

        private void FixedUpdate()
        {
            if (body == null || level == null || !level.CanMove) return;
            ApplyMovement(move);
        }

        //private void ApplyMovement(Vector2 direction)
        //{
        //    // TODO: вычислите ограниченное ускорение в плоскости и передайте его AddForce.
        //}

        private void ApplyMovement(Vector2 direction)
        {
            // Целевая скорость (горизонтальная)
            Vector3 targetVelocity = new Vector3(direction.x * maximumSpeed, 0f, direction.y * maximumSpeed);

            // Текущая горизонтальная скорость (без Y)
            Vector3 currentVelocity = body.linearVelocity;
            currentVelocity.y = 0f;

            // Разница скоростей деленная на шаг физики
            Vector3 velocityChange = (targetVelocity - currentVelocity) / Time.fixedDeltaTime;

            // Ограничиваем ускорение
            velocityChange = Vector3.ClampMagnitude(velocityChange, acceleration);

            // Применяем силу (ForceMode.Acceleration игнорирует массу)
            body.AddForce(velocityChange, ForceMode.Acceleration);
        }

        //private void OnCollisionEnter(Collision collision)
        //{
        //    // TODO: отличите Barrier от пола и вызовите BarrierHit один раз при входе в контакт.
        //}

        private void OnCollisionEnter(Collision collision)
        {
            // Проверяем, что уровень активен и это не пол (проверка через компонент Barrier)
            if (level == null || !level.CanMove) return;

            // Ищем компонент Barrier на объекте, с которым столкнулись
            if (collision.collider.GetComponentInParent<Barrier>() != null)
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
