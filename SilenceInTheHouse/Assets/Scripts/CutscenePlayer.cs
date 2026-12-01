
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using System.Collections;

[DefaultExecutionOrder(-100)]
public class CutscenePlayer : MonoBehaviour
{
    [Header("Настройки видео")]
    public VideoPlayer videoPlayer;
    public RawImage cutsceneScreen;
    public GameObject cutsceneCanvas;

    [Header("Чёрный экран (Затемнение)")]
    public GameObject fadeOverlay;
    public float fadeOutDuration = 1.5f;

    [Header("Что происходит после кат-сцены")]
    public Transform playerSpawnPoint;
    public GameObject player;

    private PlayerControllerFPS playerController;
    private MonsterAI monster;

    private bool isPlaying = false;
    private bool cutsceneEnded = false;

    void Start()
    {
        // Получаем управление игроком.
        if (player != null)
        {
            playerController = player.GetComponent<PlayerControllerFPS>();

            if (playerController != null)
                playerController.enabled = false;
            else
                Debug.LogError("CutscenePlayer: На Player отсутствует PlayerControllerFPS!");
        }
        else
        {
            Debug.LogError("CutscenePlayer: Не назначен Player!");
        }

        // Находим монстра и временно отключаем его.
        monster = FindObjectOfType<MonsterAI>();

        if (monster != null)
        {
            if (monster.Agent != null)
                monster.Agent.isStopped = true;

            monster.gameObject.SetActive(false);
        }

        // Скрываем видео.
        if (cutsceneCanvas != null)
            cutsceneCanvas.SetActive(false);

        if (cutsceneScreen != null)
            cutsceneScreen.gameObject.SetActive(false);

        // Закрываем игровой мир чёрным экраном.
        SetBlackScreen(true);
    }

    public void PlayCutscene()
    {
        if (isPlaying) return;

        if (videoPlayer == null || videoPlayer.clip == null)
        {
            Debug.LogError("CutscenePlayer: Не назначен VideoPlayer или Video Clip!");
            SkipIntro();
            return;
        }

        isPlaying = true;
        cutsceneEnded = false;

        Debug.Log("Вступительная кат-сцена запускается!");

        if (AudioManager.Instance != null)
            AudioManager.Instance.StopMenuMusic();

        if (cutsceneCanvas != null)
            cutsceneCanvas.SetActive(true);

        if (cutsceneScreen != null)
            cutsceneScreen.gameObject.SetActive(true);

        videoPlayer.Stop();
        videoPlayer.isLooping = false;
        videoPlayer.Play();

        Debug.Log("Видеоплеер запущен.");

        StartCoroutine(WaitForVideoEnd());
    }

    IEnumerator WaitForVideoEnd()
    {
        // Ждём, пока VideoPlayer действительно начнёт воспроизведение.
        while (videoPlayer != null && !videoPlayer.isPlaying)
            yield return null;

        if (videoPlayer == null || videoPlayer.clip == null)
            yield break;

        double duration = videoPlayer.clip.length;

        if (duration <= 0)
        {
            Debug.LogError("CutscenePlayer: Длительность видео равна нулю.");
            SkipIntro();
            yield break;
        }

        yield return new WaitForSecondsRealtime((float)duration);

        EndCutscene();
    }

    void EndCutscene()
    {
        if (cutsceneEnded) return;

        cutsceneEnded = true;
        isPlaying = false;

        Debug.Log("Кат-сцена окончена. Игрок просыпается!");

        // Останавливаем видео и скрываем его.
        if (videoPlayer != null)
            videoPlayer.Stop();

        if (cutsceneCanvas != null)
            cutsceneCanvas.SetActive(false);

        if (cutsceneScreen != null)
            cutsceneScreen.gameObject.SetActive(false);

        // Сохраняем чёрный экран до завершения перемещения.
        SetBlackScreen(true);

        // Перемещаем игрока в точку появления.
        MovePlayerToSpawn();

        // Возвращаем управление.
        EnablePlayer();

        // Активируем монстра.
        EnableMonster();

        // Плавно открываем игровой мир.
        StartCoroutine(FadeOutToGameplay());
    }

    public void SkipIntro()
    {
        if (isPlaying || cutsceneEnded)
            return;

        Debug.Log("Вступление пропущено. Запускаем игровой процесс.");

        // Скрываем видео, если оно было включено.
        if (videoPlayer != null)
            videoPlayer.Stop();

        if (cutsceneCanvas != null)
            cutsceneCanvas.SetActive(false);

        if (cutsceneScreen != null)
            cutsceneScreen.gameObject.SetActive(false);

        // Устанавливаем игрока в начальную точку.
        MovePlayerToSpawn();

        // Включаем игрока и монстра.
        EnablePlayer();
        EnableMonster();

        // Убираем чёрный экран без плавного перехода.
        if (fadeOverlay != null)
            fadeOverlay.SetActive(false);

        // Блокируем курсор для управления камерой.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void MovePlayerToSpawn()
    {
        if (player == null || playerSpawnPoint == null)
            return;

        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.position = playerSpawnPoint.position;
            rb.rotation = playerSpawnPoint.rotation;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        else
        {
            player.transform.position = playerSpawnPoint.position;
            player.transform.rotation = playerSpawnPoint.rotation;
        }
    }

    void EnablePlayer()
    {
        if (playerController != null)
            playerController.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void EnableMonster()
    {
        if (monster == null)
            return;

        monster.gameObject.SetActive(true);

        if (monster.Agent != null)
            monster.Agent.isStopped = false;
    }

    void SetBlackScreen(bool enabled)
    {
        if (fadeOverlay == null)
            return;

        fadeOverlay.SetActive(true);

        Image fadeImage = fadeOverlay.GetComponent<Image>();

        if (fadeImage != null)
        {
            Color color = fadeImage.color;
            color.a = enabled ? 1f : 0f;
            fadeImage.color = color;
        }

        if (!enabled)
            fadeOverlay.SetActive(false);
    }

    IEnumerator FadeOutToGameplay()
    {
        if (fadeOverlay == null)
            yield break;

        Image fadeImage = fadeOverlay.GetComponent<Image>();

        if (fadeImage == null)
        {
            fadeOverlay.SetActive(false);
            yield break;
        }

        float elapsed = 0f;
        Color color = fadeImage.color;

        color.a = 1f;
        fadeImage.color = color;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;

            color.a = Mathf.Lerp(
                1f,
                0f,
                elapsed / fadeOutDuration
            );

            fadeImage.color = color;

            yield return null;
        }

        color.a = 0f;
        fadeImage.color = color;

        fadeOverlay.SetActive(false);

        Debug.Log("Вступление завершено. Игровой мир открыт.");
    }
}
