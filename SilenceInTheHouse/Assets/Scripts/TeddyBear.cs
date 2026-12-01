
using UnityEngine;
using TMPro;

public class TeddyBear : MonoBehaviour
{
    [Header("Настройки")]
    public float interactionDistance = 2.5f;

    [Header("Ссылки")]
    public MonsterAI monster;

    [Header("Подсказка взаимодействия")]
    public TMP_Text interactionPrompt;

    [Header("Состояние")]
    public bool isPickedUp = false;
    public float lastPickupTime = -10f;

    private GameObject player;
    private Collider bearCollider;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        bearCollider = GetComponent<Collider>();

        if (player == null)
            Debug.LogError("TeddyBear: Игрок с тегом Player не найден!");

        if (interactionPrompt == null)
            Debug.LogError("TeddyBear: Не назначен Interaction Prompt!");

        HidePrompt();
    }

    void Update()
    {
        if (isPickedUp || player == null)
        {
            HidePrompt();
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            player.transform.position
        );

        bool canPickUp = distance <= interactionDistance;

        if (canPickUp)
            ShowPrompt();
        else
            HidePrompt();

        if (!canPickUp)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log(">>> НАЖАТО E У МИШКИ. ЗАПУСК PICKUP()");
            PickUp();
        }
    }

    void ShowPrompt()
    {
        if (interactionPrompt == null)
            return;

        interactionPrompt.text = "E - take";

        if (!interactionPrompt.gameObject.activeSelf)
            interactionPrompt.gameObject.SetActive(true);
    }

    void HidePrompt()
    {
        if (interactionPrompt != null &&
            interactionPrompt.gameObject.activeSelf)
        {
            interactionPrompt.gameObject.SetActive(false);
        }
    }

    public void PickUp()
    {
        if (isPickedUp || player == null)
            return;

        isPickedUp = true;
        lastPickupTime = Time.time;

        HidePrompt();

        Debug.Log(">>> МИШКА ПОДОБРАНА. ПРИКРЕПЛЕНИЕ К ИГРОКУ.");

        // Прикрепляем мишку к игроку.
        transform.SetParent(player.transform);

        transform.localPosition = new Vector3(0.4f, -0.5f, 0.6f);
        transform.localRotation = Quaternion.Euler(0, 0, 0);

        // Отключаем коллайдер.
        if (bearCollider != null)
            bearCollider.enabled = false;

        // Отключаем физику.
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
            rb.isKinematic = true;

        // Злим монстра.
        if (monster != null)
        {
            Debug.Log(">>> ВЫЗОВ MONSTER.ENRAGE()");
            monster.Enrage();
        }
    }

    public void Drop()
    {
        isPickedUp = false;

        HidePrompt();

        Debug.Log(">>> МИШКА ПОЛОЖЕН НА КРОВАТЬ.");

        transform.SetParent(null);

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
            rb.isKinematic = false;

        if (bearCollider != null)
            bearCollider.enabled = true;
    }
}
