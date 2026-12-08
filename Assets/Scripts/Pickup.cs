using UnityEngine;

namespace TrainingTrack7
{
    [RequireComponent(typeof(Collider))]
    public sealed class Pickup : MonoBehaviour
    {
        [SerializeField] private int id = 1;
        [SerializeField] private LevelController level;
        private bool taken;
        public int Id { get { return id; } }

        //private void OnTriggerEnter(Collider other)
        //{
        //    // TODO: проверьте Rigidbody и Pilot, выполните TryCollect и отключите предмет.
        //}

        private void OnTriggerEnter(Collider other)
        {
            // Если уже собран или уровня нет — выходим
            if (taken || level == null) return;

            // Проверяем, что в триггер вошел объект с Rigidbody (наш Pilot)
            Rigidbody attachedBody = other.attachedRigidbody;
            if (attachedBody == null) return;

            // Проверяем, что это именно Pilot, а не другой объект
            PilotMotor motor = attachedBody.GetComponent<PilotMotor>();
            if (motor == null || motor != level.Pilot) return;

            // Пытаемся собрать через контроллер
            if (level.TryCollect(id))
            {
                taken = true;
                gameObject.SetActive(false); // Отключаем предмет
            }
        }
    }
}
