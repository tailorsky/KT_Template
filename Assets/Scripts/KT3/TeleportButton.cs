using UnityEngine;
using UnityEngine.UI;

public class TeleportButton : MonoBehaviour
{
    [Header("Кнопка")]
    public Transform buttonTop;        // маленький цилиндр
    public float pressDepth = 0.2f;    // на сколько вниз нажимается
    public float pressSpeed = 8f;

    [Header("Телепорт")]
    public Transform teleportTarget;   // куда телепортировать
    public Transform player;

    private Vector3 buttonStartPos;
    private bool isPressed = false;
    private bool isCooldown = false;

    void Start()
    {
        buttonStartPos = buttonTop.localPosition;
    }

    void Update()
    {
        if (isPressed)
        {
            // нажимаем вниз
            Vector3 target = buttonStartPos - new Vector3(0f, pressDepth, 0f);
            buttonTop.localPosition = Vector3.MoveTowards(buttonTop.localPosition, target, pressSpeed * Time.deltaTime);

            if (Vector3.Distance(buttonTop.localPosition, target) < 0.01f && !isCooldown)
            {
                isCooldown = true;
                player.position = teleportTarget.position;
                Invoke(nameof(Release), 0.5f);
            }
        }
        else
        {
            // возвращаем обратно
            buttonTop.localPosition = Vector3.MoveTowards(buttonTop.localPosition, buttonStartPos, pressSpeed * Time.deltaTime);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            isPressed = true;
    }

    void Release()
    {
        isPressed = false;
        isCooldown = false;
    }
}