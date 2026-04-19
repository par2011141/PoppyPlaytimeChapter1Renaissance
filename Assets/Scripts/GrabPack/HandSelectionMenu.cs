using UnityEngine;
using UnityEngine.UI;

public class HandSelectionMenu : MonoBehaviour
{
    [Header("Настройки меню")]
    public GameObject menuPanel; // Панель меню (должна быть неактивна по умолчанию)
    public Transform handsContainer; // Контейнер для кнопок рук
    public GameObject handButtonPrefab; // Префаб кнопки руки
    
    [Header("Текстовые элементы")]
    public Text titleText; // Заголовок меню
    public Text descriptionText; // Описание выбранной руки
    
    [Header("Анимация")]
    public float openDuration = 0.3f; // Длительность анимации открытия
    public AnimationCurve openCurve = AnimationCurve.EaseInOut(0, 0, 1, 1); // Кривая анимации
    
    private bool isOpen = false;
    private CanvasGroup canvasGroup;
    
    void Awake()
    {
        if (menuPanel == null)
        {
            Debug.LogError("HandSelectionMenu: Не назначен menuPanel!");
            return;
        }
        
        // Получаем или добавляем CanvasGroup для анимации прозрачности
        canvasGroup = menuPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = menuPanel.AddComponent<CanvasGroup>();
        }
        
        // Скрываем меню при старте
        menuPanel.SetActive(false);
    }
    
    /// <summary>
    /// Открывает меню выбора рук
    /// </summary>
    public void OpenMenu()
    {
        if (isOpen) return;
        
        menuPanel.SetActive(true);
        isOpen = true;
        
        // Очищаем старые кнопки и создаем новые
        RefreshHandButtons();
        
        // Запускаем анимацию открытия
        StartCoroutine(AnimateOpen());
    }
    
    /// <summary>
    /// Закрывает меню выбора рук
    /// </summary>
    public void CloseMenu()
    {
        if (!isOpen) return;
        
        isOpen = false;
        
        // Запускаем анимацию закрытия
        StartCoroutine(AnimateClose());
    }
    
    /// <summary>
    /// Обновляет кнопки рук в меню
    /// </summary>
    public void RefreshHandButtons()
    {
        if (handsContainer == null || handButtonPrefab == null)
        {
            Debug.LogError("HandSelectionMenu: Не настроены handsContainer или handButtonPrefab!");
            return;
        }
        
        // Очищаем старые кнопки
        foreach (Transform child in handsContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Получаем доступные руки из менеджера
        GrabPackManager manager = GrabPackManager.Instance;
        if (manager == null)
        {
            Debug.LogError("HandSelectionMenu: Не найден GrabPackManager!");
            return;
        }
        
        // Создаем кнопки для каждой руки
        for (int i = 0; i < manager.availableHands.Count; i++)
        {
            HandData handData = manager.availableHands[i];
            
            // Создаем кнопку
            GameObject buttonObj = Instantiate(handButtonPrefab, handsContainer);
            
            // Настраиваем кнопку
            HandButton handButton = buttonObj.GetComponent<HandButton>();
            if (handButton != null)
            {
                handButton.Setup(handData, i, this);
            }
            else
            {
                Debug.LogError($"На объекте {buttonObj.name} нет компонента HandButton!");
            }
        }
        
        // Обновляем описание текущей руки
        UpdateDescription(manager.GetCurrentRightHandData());
    }
    
    /// <summary>
    /// Выбирает руку по индексу
    /// </summary>
    public void SelectHand(int handIndex)
    {
        GrabPackManager manager = GrabPackManager.Instance;
        if (manager != null)
        {
            manager.EquipRightHand(handIndex);
            UpdateDescription(manager.GetCurrentRightHandData());
        }
    }
    
    /// <summary>
    /// Обновляет текст описания
    /// </summary>
    void UpdateDescription(HandData handData)
    {
        if (descriptionText != null && handData != null)
        {
            descriptionText.text = $"<b>{handData.handName}</b>\n\n{handData.description}";
        }
    }
    
    /// <summary>
    /// Анимация открытия меню
    /// </summary>
    System.Collections.IEnumerator AnimateOpen()
    {
        float elapsed = 0f;
        
        while (elapsed < openDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / openDuration);
            float easedT = openCurve.Evaluate(t);
            
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, easedT);
            canvasGroup.interactable = easedT >= 1f;
            canvasGroup.blocksRaycasts = easedT >= 1f;
            
            yield return null;
        }
        
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }
    
    /// <summary>
    /// Анимация закрытия меню
    /// </summary>
    System.Collections.IEnumerator AnimateClose()
    {
        float elapsed = 0f;
        
        while (elapsed < openDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / openDuration);
            float easedT = openCurve.Evaluate(t);
            
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, easedT);
            
            yield return null;
        }
        
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        menuPanel.SetActive(false);
    }
}
