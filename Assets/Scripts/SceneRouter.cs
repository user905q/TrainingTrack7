using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrainingTrack7
{
    public sealed class SceneRouter : MonoBehaviour
    {
        public bool Busy { get; private set; }
        public float Progress { get; private set; }
        public string Status { get; private set; } = "";

        public bool Request(string sceneName)
        {
            if (Busy) return false;
            if (sceneName != "Menu" && sceneName != "Track01" && sceneName != "Track02")
            { Status = "Неизвестный уровень."; return false; }
            if (sceneName == "Track02" && new ProgressStore().Unlocked < 2)
            { Status = "Сначала завершите первый уровень."; return false; }
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            { Status = "Добавьте сцену " + sceneName + " в Scene List."; return false; }
            Busy = true;
            Progress = 0f;
            Status = "Загрузка...";
            StartCoroutine(LoadRoutine(sceneName));
            return true;
        }

        private AsyncOperation BeginLoad(string sceneName)
        {
            try { return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single); }
            catch (Exception ex) { Status = "Ошибка загрузки: " + ex.Message; return null; }
        }

        //private IEnumerator LoadRoutine(string sceneName)
        //{
        //    // TODO: начните LoadSceneAsync через BeginLoad и ожидайте кадры до isDone.
        //    Status = "Завершите LoadRoutine по условию работы.";
        //    Busy = false;
        //    yield break;
        //}

        private IEnumerator LoadRoutine(string sceneName)
        {
            // Запускаем асинхронную загрузку сцены
            AsyncOperation operation = BeginLoad(sceneName);

            // Если загрузка не началась (ошибка), завершаем
            if (operation == null)
            {
                Busy = false;
                yield break;
            }

            // Ждем, пока сцена не загрузится (isDone)
            while (!operation.isDone)
            {
                // operation.progress доходит до 0.9, так как активация занимает время
                Progress = Mathf.Clamp01(operation.progress / 0.9f);
                yield return null; // Ждем следующий кадр
            }

            Progress = 1f;
            Busy = false; // Сцена загружена
        }
    }
}
