using System;
using UnityEngine;

namespace TrainingTrack7
{
    public sealed class LevelController : MonoBehaviour
    {
        [SerializeField] private int levelNumber = 1;
        [SerializeField] private PilotMotor pilot;
        [SerializeField] private SceneRouter router;
        private readonly ProgressStore progress = new ProgressStore();
        public RunState State { get; private set; }
        public PilotMotor Pilot { get { return pilot; } }
        public int LevelNumber { get { return levelNumber; } }
        public string Status { get; private set; } = "Соберите три предмета и войдите в зелёную зону.";
        public event Action Changed;
        public bool CanMove { get { return isActiveAndEnabled && State != null && !State.Finished && router != null && !router.Busy; } }

        private void Awake()
        {
            State = new RunState(3); // На каждом уровне находятся три предмета с Id 1, 2, 3.
        }
        private void OnEnable() { if (pilot != null) pilot.BarrierHit += OnBarrierHit; }
        private void OnDisable() { if (pilot != null) pilot.BarrierHit -= OnBarrierHit; }
        private void Start()
        {
            if (pilot == null || router == null) Status = "Назначьте Pilot и Router в Inspector.";
            if (levelNumber > progress.Unlocked)
            {
                Status = "Уровень ещё закрыт. Начните с меню.";
                enabled = false;
                if (pilot != null) pilot.enabled = false;
            }
            Changed?.Invoke();
        }
        private void Update()
        {
            if (CanMove) State.Tick(Time.deltaTime);
        }
        public bool TryCollect(int id)
        {
            if (!CanMove || !State.Collect(id)) return false;
            Status = "Предмет собран: " + State.Collected + " из " + State.Required;
            Changed?.Invoke();
            return true;
        }
        private void OnBarrierHit()
        {
            if (!CanMove) return;
            State.AddHit();
            Status = "Контакт с препятствием. Событий: " + State.Hits;
            Changed?.Invoke();
        }
        //public bool TryFinish()
        //{
        //    // TODO: потребуйте все предметы, завершите попытку, остановите объект и сохраните результат.
        //    Status = "Завершите TryFinish по условию работы.";
        //    Changed?.Invoke();
        //    return false;
        //}

        public bool TryFinish()
        {
            // Проверяем, что уровень активен, собраны все предметы и время положительное
            if (!CanMove || State.Collected < State.Required || State.Seconds <= 0) return false;

            // Завершаем попытку (RunState сам отклонит повторный вызов)
            if (State.Finish())
            {
                // ИСПРАВЛЕНО: State.Time заменено на State.Seconds
                Status = "Уровень пройден! Время: " + State.Seconds.ToString("F2") + " с";

                if (pilot != null) pilot.StopMotion(); // Останавливаем куб

                // Сохраняем прогресс (передаем float, поэтому приводим double к float)
                progress.RecordCompletion(levelNumber, (float)State.Seconds);

                Changed?.Invoke();
                return true;
            }
            return false;
        }
    }
}
