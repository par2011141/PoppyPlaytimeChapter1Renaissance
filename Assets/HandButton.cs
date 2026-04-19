using UnityEngine;
using UnityEngine.UI;

public class HandButton : MonoBehaviour
{
    public Text handNameText; // Текст с названием руки
    public Image handIconImage; // Иконка руки (опционально)
    public Button selectButton; // Компонент кнопки

    private int handIndex;
    private HandSelectionMenu menu;

    /// <summary>
    /// Инициализация кнопки данными руки
    /// </summary>
    public void Initialize(HandData handData, int index, HandSelectionMenu parentMenu)
    {
        handIndex = index;
        menu = parentMenu;

        if (handNameText != null)
        {
            handNameText.text = handData.handName;
        }

        // Если есть иконка - можно настроить её здесь
        // if (handIconImage != null && handData.handIcon != null) { ... }

        // Подписываемся на клик кнопки
        if (selectButton == null)
        {
            selectButton = GetComponent<Button>();
        }

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners(); // Очищаем старые слушатели
            selectButton.onClick.AddListener(() => OnHandSelected());
        }
    }

    void OnHandSelected()
    {
        if (menu != null)
        {
            menu.SelectHand(handIndex);
        }
    }
}
