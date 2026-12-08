using System;
using UnityEngine;

namespace TrainingTrack7
{
    public sealed class ProgressStore
    {
        private readonly string prefix;
        public ProgressStore(string prefix = "SSRIP7.Progress.")
        {
            if (string.IsNullOrWhiteSpace(prefix)) throw new ArgumentException("Нужен префикс ключей.");
            this.prefix = prefix;
        }
        public int Unlocked { get { return Mathf.Clamp(PlayerPrefs.GetInt(prefix + "Unlocked", 1), 1, ProgressRules.LevelCount); } }

        public float Best(int level)
        {
            ProgressRules.CheckLevel(level);
            float value = PlayerPrefs.GetFloat(prefix + "Best." + level, 0f);
            return float.IsNaN(value) || float.IsInfinity(value) || value < 0 ? 0f : value;
        }

        //public void RecordCompletion(int level, float seconds)
        //{
        //    // TODO: проверьте параметры, сохраните лучший результат и доступный уровень, затем Save.
        //    Debug.LogWarning("Сохранение пока не реализовано. Завершите RecordCompletion.");
        //}

        public void RecordCompletion(int level, float seconds)
        {
            // Проверка входных данных
            ProgressRules.CheckLevel(level);
            if (seconds <= 0f || float.IsNaN(seconds) || float.IsInfinity(seconds))
                throw new ArgumentException("Время должно быть положительным.");

            // Записываем новый рекорд, если время лучше предыдущего (или его не было)
            float currentBest = Best(level);
            if (currentBest <= 0f || seconds < currentBest)
            {
                PlayerPrefs.SetFloat(prefix + "Best." + level, seconds);
            }

            // Открываем следующий уровень (если текущий был первым и это не последний уровень)
            if (level < ProgressRules.LevelCount && Unlocked < level + 1)
            {
                PlayerPrefs.SetInt(prefix + "Unlocked", level + 1);
            }

            PlayerPrefs.Save(); // Обязательно сохраняем!
        }

        public void Reset()
        {
            PlayerPrefs.DeleteKey(prefix + "Unlocked");
            for (int level = 1; level <= ProgressRules.LevelCount; level++)
                PlayerPrefs.DeleteKey(prefix + "Best." + level);
            PlayerPrefs.Save();
        }
    }
}
