using System.Collections.Generic;
using UnityEngine;

public class GrabPackManager : MonoBehaviour
{
    [Header("Настройки менеджера")]
    public static GrabPackManager Instance { get; private set; }
    
    [Header("Левая рука (синяя - всегда одинаковая)")]
    public Transform leftHandSpawnPoint; // Точка спавна левой руки
    public GameObject leftHandPrefab; // Префаб синей левой руки
    private GameObject currentLeftHand;
    
    [Header("Правая рука (сменная)")]
    public Transform rightHandSpawnPoint; // Точка спавна правой руки
    public List<HandData> availableHands = new List<HandData>(); // Список доступных рук
    private GameObject currentRightHand;
    private HandData currentRightHandData;
    private int currentHandIndex = 0;
    
    [Header("Настройки управления")]
    public KeyCode openMenuKey = KeyCode.Tab; // Клавиша открытия меню
    public KeyCode switchHandKey = KeyCode.E; // Клавиша переключения рук
    
    [Header("Ссылки")]
    public HandSelectionMenu handSelectionMenu; // Ссылка на меню выбора рук
    
    private bool isMenuOpen = false;
    
    void Awake()
    {
        // Создаем единственный экземпляр менеджера
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // Инициализация левой руки
        SpawnLeftHand();
        
        // Инициализация правой руки (первая из списка)
        if (availableHands.Count > 0)
        {
            EquipRightHand(0);
        }
    }
    
    void Update()
    {
        // Открытие/закрытие меню выбора рук
        if (Input.GetKeyDown(openMenuKey))
        {
            ToggleMenu();
        }
        
        // Быстрое переключение рук (если меню закрыто)
        if (!isMenuOpen && Input.GetKeyDown(switchHandKey))
        {
            SwitchToNextHand();
        }
    }
    
    #region Левая рука (синяя)
    
    /// <summary>
    /// Создает левую синюю руку (неизменяемую)
    /// </summary>
    void SpawnLeftHand()
    {
        if (leftHandPrefab == null || leftHandSpawnPoint == null)
        {
            Debug.LogWarning("Левая рука не настроена! Проверьте префаб и точку спавна.");
            return;
        }
        
        // Удаляем старую руку если есть
        if (currentLeftHand != null)
        {
            Destroy(currentLeftHand);
        }
        
        // Создаем новую левую руку
        currentLeftHand = Instantiate(leftHandPrefab, leftHandSpawnPoint.position, leftHandSpawnPoint.rotation);
        currentLeftHand.transform.SetParent(leftHandSpawnPoint);
        currentLeftHand.transform.localPosition = Vector3.zero;
        currentLeftHand.transform.localRotation = Quaternion.identity;
        
        Debug.Log("Левая синяя рука установлена!");
    }
    
    #endregion
    
    #region Правая рука (сменная)
    
    /// <summary>
    /// Экипирует правую руку по индексу из списка доступных рук
    /// </summary>
    public void EquipRightHand(int handIndex)
    {
        if (handIndex < 0 || handIndex >= availableHands.Count)
        {
            Debug.LogError("Неверный индекс руки!");
            return;
        }
        
        HandData handData = availableHands[handIndex];
        
        if (handData.handPrefab == null)
        {
            Debug.LogError($"У руки '{handData.handName}' не установлен префаб!");
            return;
        }
        
        // Удаляем текущую правую руку
        if (currentRightHand != null)
        {
            Destroy(currentRightHand);
        }
        
        // Создаем новую правую руку
        currentRightHand = Instantiate(handData.handPrefab, rightHandSpawnPoint.position, rightHandSpawnPoint.rotation);
        currentRightHand.transform.SetParent(rightHandSpawnPoint);
        currentRightHand.transform.localPosition = Vector3.zero;
        currentRightHand.transform.localRotation = Quaternion.identity;
        
        // Сохраняем данные о текущей руке
        currentRightHandData = handData;
        currentHandIndex = handIndex;
        
        Debug.Log($"Экипирована правая рука: {handData.handName}");
        
        // Если меню открыто, обновляем его
        if (handSelectionMenu != null && isMenuOpen)
        {
            handSelectionMenu.RefreshHandButtons();
        }
    }
    
    /// <summary>
    /// Переключается на следующую руку в списке
    /// </summary>
    public void SwitchToNextHand()
    {
        if (availableHands.Count <= 1) return;
        
        currentHandIndex = (currentHandIndex + 1) % availableHands.Count;
        EquipRightHand(currentHandIndex);
    }
    
    /// <summary>
    /// Получает данные о текущей правой руке
    /// </summary>
    public HandData GetCurrentRightHandData()
    {
        return currentRightHandData;
    }
    
    /// <summary>
    /// Получает текущий индекс правой руки
    /// </summary>
    public int GetCurrentHandIndex()
    {
        return currentHandIndex;
    }
    
    #endregion
    
    #region Меню
    
    /// <summary>
    /// Открывает/закрывает меню выбора рук
    /// </summary>
    public void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;
        
        if (handSelectionMenu != null)
        {
            if (isMenuOpen)
            {
                handSelectionMenu.OpenMenu();
            }
            else
            {
                handSelectionMenu.CloseMenu();
            }
        }
        
        // Блокируем управление персонажем когда меню открыто
        Time.timeScale = isMenuOpen ? 0f : 1f;
        Cursor.lockState = isMenuOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isMenuOpen;
    }
    
    /// <summary>
    /// Проверяет, открыто ли меню
    /// </summary>
    public bool IsMenuOpen()
    {
        return isMenuOpen;
    }
    
    #endregion
}
