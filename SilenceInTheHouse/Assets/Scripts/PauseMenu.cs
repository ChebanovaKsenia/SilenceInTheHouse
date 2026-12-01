
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.AI;
using System.Collections;

public class PauseMenu : MonoBehaviour
{
    [Header("Основная панель паузы")]
    public GameObject pauseMenuBackground;
    public GameObject[] pauseButtons;

    [Header("Панель настроек")]
    public GameObject settingsCanvas;
    public SettingsMenu settingsMenu;
    public Button settingsBackButton;
    public Button settingsResetButton;
    public Button settingsSaveButton;

    [Header("Подтверждение выхода")]
    public GameObject exitConfirmationPanel;
    public Button yesButton;
    public Button noButton;

    [Header("Кнопки паузы")]
    public Button continueButton;
    public Button settingsButton;
    public Button mainMenuButton;
    public Button exitButton;

    [Header("Игрок")]
    public PlayerControllerFPS playerController;
    public FirstPersonCamera firstPersonCamera;
    public Rigidbody playerRigidbody;

    [Header("Монстр")]
    public MonsterAI monsterAI;
    public NavMeshAgent monsterAgent;

    [Header("Переход в главное меню")]
    public string mainMenuSceneName = "MainMenuScene";
    public float fadeDuration = 1.5f;

    private bool isPaused;
    private bool isSettingsOpen;
    private bool isExitConfirmationOpen;
    private bool isTransitioning;

    private bool playerControllerWasEnabled;
    private bool cameraWasEnabled;
    private bool monsterAIWasEnabled;
    private bool monsterWasStopped;

    private Image fadeImage;

    private void Start()
    {
        Time.timeScale = 1f;

        isPaused = false;
        isSettingsOpen = false;
        isExitConfirmationOpen = false;

        // Автоматически ищем SettingsMenu на SettingsCanvas.
        if (settingsMenu == null && settingsCanvas != null)
        {
            settingsMenu = settingsCanvas.GetComponent<SettingsMenu>();
        }

        if (settingsMenu == null && settingsCanvas != null)
        {
            Debug.LogError(
                "На SettingsCanvas отсутствует компонент SettingsMenu!",
                settingsCanvas
            );
        }

        if (pauseMenuBackground != null)
            pauseMenuBackground.SetActive(false);

        SetPauseButtonsActive(false);

        if (settingsCanvas != null)
            settingsCanvas.SetActive(false);

        if (exitConfirmationPanel != null)
            exitConfirmationPanel.SetActive(false);

        CreateFadeOverlay();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ConnectButtons();
    }

    private void OnDestroy()
    {
        DisconnectButtons();

        if (Time.timeScale == 0f)
            Time.timeScale = 1f;
    }

    private void Update()
    {
        if (isTransitioning)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isExitConfirmationOpen)
            {
                CloseExitConfirmation();
                return;
            }

            if (isSettingsOpen)
            {
                ReturnFromSettings();
                return;
            }

            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void ConnectButtons()
    {
        if (continueButton != null)
            continueButton.onClick.AddListener(ResumeGame);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);

        if (exitButton != null)
            exitButton.onClick.AddListener(OpenExitConfirmation);

        if (settingsBackButton != null)
            settingsBackButton.onClick.AddListener(ReturnFromSettings);

        if (settingsResetButton != null)
            settingsResetButton.onClick.AddListener(ResetSettings);

        if (settingsSaveButton != null)
            settingsSaveButton.onClick.AddListener(SaveSettings);

        if (yesButton != null)
            yesButton.onClick.AddListener(ConfirmExit);

        if (noButton != null)
            noButton.onClick.AddListener(CloseExitConfirmation);
    }

    private void DisconnectButtons()
    {
        if (continueButton != null)
            continueButton.onClick.RemoveListener(ResumeGame);

        if (settingsButton != null)
            settingsButton.onClick.RemoveListener(OpenSettings);

        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(GoToMainMenu);

        if (exitButton != null)
            exitButton.onClick.RemoveListener(OpenExitConfirmation);

        if (settingsBackButton != null)
            settingsBackButton.onClick.RemoveListener(ReturnFromSettings);

        if (settingsResetButton != null)
            settingsResetButton.onClick.RemoveListener(ResetSettings);

        if (settingsSaveButton != null)
            settingsSaveButton.onClick.RemoveListener(SaveSettings);

        if (yesButton != null)
            yesButton.onClick.RemoveListener(ConfirmExit);

        if (noButton != null)
            noButton.onClick.RemoveListener(CloseExitConfirmation);
    }

    public void PauseGame()
    {
        if (isPaused || isTransitioning)
            return;

        isPaused = true;

        // Останавливаем игровое время.
        Time.timeScale = 0f;

        // Запоминаем состояние управления игроком.
        if (playerController != null)
        {
            playerControllerWasEnabled = playerController.enabled;
            playerController.enabled = false;
        }

        // Останавливаем вращение камеры.
        if (firstPersonCamera != null)
        {
            cameraWasEnabled = firstPersonCamera.enabled;
            firstPersonCamera.enabled = false;
        }

        // Останавливаем физическое движение игрока.
        if (playerRigidbody != null)
        {
            playerRigidbody.velocity = Vector3.zero;
            playerRigidbody.angularVelocity = Vector3.zero;
        }

        // Останавливаем монстра.
        if (monsterAI != null)
        {
            monsterAIWasEnabled = monsterAI.enabled;
            monsterAI.enabled = false;
        }

        if (monsterAgent != null)
        {
            monsterWasStopped = monsterAgent.isStopped;
            monsterAgent.isStopped = true;
        }

        if (pauseMenuBackground != null)
            pauseMenuBackground.SetActive(true);

        SetPauseButtonsActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Игра поставлена на паузу.");
    }

    public void ResumeGame()
    {
        if (!isPaused || isTransitioning)
            return;

        if (isSettingsOpen)
            ReturnFromSettings();

        if (isExitConfirmationOpen)
            CloseExitConfirmation();

        isPaused = false;

        if (pauseMenuBackground != null)
            pauseMenuBackground.SetActive(false);

        SetPauseButtonsActive(false);

        // Сначала возобновляем игровое время.
        Time.timeScale = 1f;

        // Возвращаем управление игроком.
        if (playerController != null)
            playerController.enabled = playerControllerWasEnabled;

        // Возвращаем управление камерой.
        if (firstPersonCamera != null)
            firstPersonCamera.enabled = cameraWasEnabled;

        // Возвращаем монстра.
        if (monsterAI != null)
            monsterAI.enabled = monsterAIWasEnabled;

        if (monsterAgent != null)
            monsterAgent.isStopped = monsterWasStopped;

        // В самом конце блокируем и скрываем курсор.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Игра продолжена.");
    }

    private void SetPauseButtonsActive(bool value)
    {
        if (pauseButtons == null)
            return;

        foreach (GameObject buttonObject in pauseButtons)
        {
            if (buttonObject != null)
                buttonObject.SetActive(value);
        }
    }

    public void OpenSettings()
    {
        if (!isPaused || settingsCanvas == null)
            return;

        isSettingsOpen = true;

        if (pauseMenuBackground != null)
            pauseMenuBackground.SetActive(false);

        SetPauseButtonsActive(false);

        settingsCanvas.SetActive(true);

        if (settingsMenu != null)
            settingsMenu.OpenSettings();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Открыты настройки из паузы.");
    }

    public void ReturnFromSettings()
    {
        if (!isSettingsOpen)
            return;

        if (settingsMenu != null)
            settingsMenu.CloseSettings();

        if (settingsCanvas != null)
            settingsCanvas.SetActive(false);

        isSettingsOpen = false;

        if (pauseMenuBackground != null)
            pauseMenuBackground.SetActive(true);

        SetPauseButtonsActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Возврат из настроек в меню паузы.");
    }

    public void ResetSettings()
    {
        if (settingsMenu != null)
            settingsMenu.ResetSettings();
    }

    public void SaveSettings()
    {
        if (settingsMenu != null)
            settingsMenu.SaveSettings();
    }

    public void OpenExitConfirmation()
    {
        if (!isPaused || exitConfirmationPanel == null)
            return;

        isExitConfirmationOpen = true;
        exitConfirmationPanel.SetActive(true);

        Debug.Log("Открыто подтверждение выхода.");
    }

    public void CloseExitConfirmation()
    {
        if (exitConfirmationPanel != null)
            exitConfirmationPanel.SetActive(false);

        isExitConfirmationOpen = false;

        Debug.Log("Выход отменён.");
    }

    public void ConfirmExit()
    {
        SaveSettings();

        Debug.Log("Выход из игры.");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void GoToMainMenu()
    {
        if (!isPaused || isTransitioning)
            return;

        StartCoroutine(LoadMainMenu());
    }

    private IEnumerator LoadMainMenu()
    {
        isTransitioning = true;

        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);

            float elapsed = 0f;
            Color color = fadeImage.color;
            color.a = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;

                color.a = Mathf.Clamp01(elapsed / fadeDuration);
                fadeImage.color = color;

                yield return null;
            }

            color.a = 1f;
            fadeImage.color = color;
        }

        if (settingsMenu != null)
            settingsMenu.SaveSettings();

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void CreateFadeOverlay()
    {
        GameObject fadeObject = new GameObject("PauseFadeOverlay");

        fadeObject.transform.SetParent(transform, false);

        RectTransform rect = fadeObject.AddComponent<RectTransform>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        fadeImage = fadeObject.AddComponent<Image>();
        fadeImage.color = new Color(0f, 0f, 0f, 0f);
        fadeImage.raycastTarget = false;

        fadeObject.transform.SetAsLastSibling();
        fadeObject.SetActive(false);
    }
}
