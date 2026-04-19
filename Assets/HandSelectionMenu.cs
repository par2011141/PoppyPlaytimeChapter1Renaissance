using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HandSelectionMenu : MonoBehaviour
{
    [Header("Ссылки на компоненты")]
    public GrabPackManager grabPackManager; // Ссылка на менеджер грабпака
    public GameObject handSelectionPanel; // Панель меню выбора рук (должна быть неактивна по умолчанию)
    public Transform handsListContainer; // Контейнер, куда будут создаваться кнопки
    
    [Header("Префабы")]
    public GameObject handButtonPrefab; // Префаб кнопки руки (должен иметь компонент HandButton)

    private bool isMenuOpen = false;

    void Start()
    {
        if (handSelectionPanel != null)
        {
            handSelectionPanel.SetActive(false);
        }
    }

    void Update()
    {
        // Открытие/закрытие меню по клавише Tab (можно изменить)
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleMenu();
        }
        
        // Быстрое переключение колесиком мыши или клавишами, если меню закрыто
        if (!isMenuOpen)
        {
            if (Input.GetAxis("Mouse ScrollWheel") > 0f)
            {
                grabPackManager.NextRightHand();
            }
            else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
            {
                grabPackManager.PreviousRightHand();
            }
            
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                grabPackManager.NextRightHand();
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                grabPackManager.PreviousRightHand();
            }
        }
    }

    public void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;
        
        if (handSelectionPanel != null)
        {
            handSelectionPanel.SetActive(isMenuOpen);
        }

        if (isMenuOpen)
        {
            PopulateHandsList();
        }
    }

    /// <summary>
    /// Заполняет список кнопок доступными руками
    /// </summary>
    void PopulateHandsList()
    {
        // Очищаем старые кнопки
        foreach (Transform child in handsListContainer)
        {
            Destroy(child.gameObject);
        }

        if (grabPackManager == null || grabPackManager.availableHands.Count == 0)
        {
            Debug.LogWarning("Нет доступных рук для отображения в меню!");
            return;
        }

        // Создаем кнопку для каждой руки
        for (int i = 0; i < grabPackManager.availableHands.Count; i++)
        {
            HandData handData = grabPackManager.availableHands[i];
            
            GameObject newButtonObj = Instantiate(handButtonPrefab, handsListContainer);
            
            HandButton handButton = newButtonObj.GetComponent<HandButton>();
            if (handButton != null)
            {
                handButton.Initialize(handData, i, this);
            }
            else
            {
                Debug.LogError($"На префабе кнопки {handButtonPrefab.name} нет компонента HandButton!");
            }
        }
    }

    /// <summary>
    /// Вызывается при выборе руки из меню
    /// </summary>
    public void SelectHand(int index)
    {
        grabPackManager.EquipRightHand(index);
        ToggleMenu(); // Закрываем меню после выбора
    }
}
