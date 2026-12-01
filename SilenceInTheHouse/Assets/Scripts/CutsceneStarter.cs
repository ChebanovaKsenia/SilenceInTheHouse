
using UnityEngine;
using System.Collections;

[DefaultExecutionOrder(100)]
public class CutsceneStarter : MonoBehaviour
{
    [Header("Ссылка на кат-сцену")]
    public CutscenePlayer cutscenePlayer;

    [Header("Задержка перед запуском (секунды)")]
    public float delay = 0f;

    private const string INTRO_KEY = "PlayIntroCutscene";

    void Start()
    {
        if (cutscenePlayer == null)
        {
            Debug.LogError("CutsceneStarter: Не назначен CutscenePlayer!");
            return;
        }

        // Проверяем, было ли нажатие кнопки Играть.
        bool shouldPlayIntro = PlayerPrefs.GetInt(INTRO_KEY, 0) == 1;

        // Сразу сбрасываем флаг, чтобы повторная загрузка
        // MainLevel после смерти не запускала вступление.
        PlayerPrefs.SetInt(INTRO_KEY, 0);
        PlayerPrefs.Save();

        if (shouldPlayIntro)
        {
            Debug.Log("Первый запуск игры. Запускаем вступительную кат-сцену.");

            if (delay > 0f)
                StartCoroutine(StartIntroAfterDelay());
            else
                cutscenePlayer.PlayCutscene();
        }
        else
        {
            Debug.Log("Повторный запуск уровня. Пропускаем вступительную кат-сцену.");

            cutscenePlayer.SkipIntro();
        }
    }

    IEnumerator StartIntroAfterDelay()
    {
        yield return new WaitForSecondsRealtime(delay);

        cutscenePlayer.PlayCutscene();
    }
}
