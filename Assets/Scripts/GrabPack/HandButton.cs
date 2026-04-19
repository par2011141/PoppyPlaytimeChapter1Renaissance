using UnityEngine;
using UnityEngine.UI;

public class HandButton : MonoBehaviour
{
    [Header("Элементы кнопки")]
    public Text handNameText; // Текст с названием руки
    public Image handIconImage; // Иконка руки (опционально)
    public Image backgroundImage; // Фон кнопки для подсветки
    
    [Header("Цвета")]
    public Color normalColor = new Color(0.2f, 0.2f, 0.2f, 0.8f); // Обычный цвет
    public Color hoverColor = new Color(0.4f, 0.4f, 0.4f, 0.9f); // Цвет при наведении
    public Color selectedColor = new Color(0.2f, 0.6f, 1f, 0.9f); // Цвет выбранной руки
    
    private HandData handData;
    private int handIndex;
    private HandSelectionMenu menu;
    private Button button;
    private bool isSelected = false;
    
    void Awake()
    {
        button = GetComponent<Button>();
        if (button == null)
        {
            Debug.LogError("HandButton: На объекте нет компонента Button!");
            return;
        }
        
        // Настраиваем события кнопки
        button.onClick.AddListener(OnButtonClick);
    }
    
    /// <summary>
    /// Инициализирует кнопку данными о руке
    /// </summary>
    public void Setup(HandData data, int index, HandSelectionMenu selectionMenu)
    {
        handData = data;
        handIndex = index;
        menu = selectionMenu;
        
        // Устанавливаем название
        if (handNameText != null)
        {
            handNameText.text = data.handName;
        }
        
        // Устанавливаем иконку если есть
        if (handIconImage != null && data.handIcon != null)
        {
            handIconImage.sprite = data.handIcon;
            handIconImage.enabled = true;
        }
        else if (handIconImage != null)
        {
            handIconImage.enabled = false;
        }
        
        // Проверяем, является ли эта рука текущей
        UpdateSelectionState();
    }
    
    /// <summary>
    /// Обновляет состояние выделения кнопки
    /// </summary>
    public void UpdateSelectionState()
    {
        GrabPackManager manager = GrabPackManager.Instance;
        if (manager != null)
        {
            isSelected = (manager.GetCurrentHandIndex() == handIndex);
            UpdateVisuals();
        }
    }
    
    /// <summary>
    /// Обновляет визуальное отображение кнопки
    /// </summary>
    void UpdateVisuals()
    {
        if (backgroundImage != null)
        {
            if (isSelected)
            {
                backgroundImage.color = selectedColor;
            }
            else
            {
                backgroundImage.color = normalColor;
            }
        }
    }
    
    /// <summary>
    /// Обработчик наведения мыши
    /// </summary>
    public void OnPointerEnter()
    {
        if (!isSelected && backgroundImage != null)
        {
            backgroundImage.color = hoverColor;
        }
    }
    
    /// <summary>
    /// Обработчик ухода мыши
    /// </summary>
    public void OnPointerExit()
    {
        UpdateVisuals();
    }
    
    /// <summary>
    /// Обработчик клика по кнопке
    /// </summary>
    void OnButtonClick()
    {
        if (menu != null)
        {
            menu.SelectHand(handIndex);
            
            // Обновляем все кнопки чтобы показать новую выбранную руку
            RefreshAllButtons();
        }
    }
    
    /// <summary>
    /// Обновляет все кнопки в меню
    /// </summary>
    void RefreshAllButtons()
    {
        if (menu == null || transform.parent == null) return;
        
        foreach (Transform child in transform.parent)
        {
            HandButton otherButton = child.GetComponent<HandButton>();
            if (otherButton != null && otherButton != this)
            {
                otherButton.UpdateSelectionState();
            }
        }
        
        UpdateSelectionState();
    }
}
