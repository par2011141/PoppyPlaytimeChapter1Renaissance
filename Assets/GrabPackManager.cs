using UnityEngine;
using System.Collections.Generic;

public class GrabPackManager : MonoBehaviour
{
    [Header("Настройки левой руки (Синяя - неизменная)")]
    public Transform leftHandSpawnPoint; // Точка спавна левой руки
    private GameObject currentLeftHand;
    public GameObject defaultBlueHandPrefab; // Префаб синей руки

    [Header("Настройки правой руки (Сменяемые)")]
    public Transform rightHandSpawnPoint; // Точка спавна правой руки
    private GameObject currentRightHand;
    
    [Tooltip("Список доступных рук для правой стороны. Добавляйте новые через Inspector!")]
    public List<HandData> availableHands = new List<HandData>();
    
    private int currentRightHandIndex = 0;

    void Start()
    {
        // Инициализация левой руки (синяя, всегда одна и та же)
        if (defaultBlueHandPrefab != null && leftHandSpawnPoint != null)
        {
            currentLeftHand = Instantiate(defaultBlueHandPrefab, leftHandSpawnPoint.position, leftHandSpawnPoint.rotation);
            currentLeftHand.transform.SetParent(leftHandSpawnPoint);
            currentLeftHand.transform.localPosition = Vector3.zero;
            currentLeftHand.transform.localRotation = Quaternion.identity;
        }

        // Инициализация правой руки (первая из списка)
        if (availableHands.Count > 0 && rightHandSpawnPoint != null)
        {
            EquipRightHand(0);
        }
        else
        {
            Debug.LogWarning("Список доступных рук пуст! Добавьте руки в массив Available Hands в инспекторе.");
        }
    }

    /// <summary>
    /// Переключает правую руку на следующую в списке
    /// </summary>
    public void NextRightHand()
    {
        if (availableHands.Count == 0) return;

        currentRightHandIndex++;
        if (currentRightHandIndex >= availableHands.Count)
        {
            currentRightHandIndex = 0; // Зацикливаем список
        }
        
        EquipRightHand(currentRightHandIndex);
    }

    /// <summary>
    /// Переключает правую руку на предыдущую в списке
    /// </summary>
    public void PreviousRightHand()
    {
        if (availableHands.Count == 0) return;

        currentRightHandIndex--;
        if (currentRightHandIndex < 0)
        {
            currentRightHandIndex = availableHands.Count - 1;
        }
        
        EquipRightHand(currentRightHandIndex);
    }

    /// <summary>
    /// Надевает конкретную руку по индексу
    /// </summary>
    public void EquipRightHand(int index)
    {
        if (index < 0 || index >= availableHands.Count)
        {
            Debug.LogError("Неверный индекс руки!");
            return;
        }

        // Удаляем текущую правую руку
        if (currentRightHand != null)
        {
            Destroy(currentRightHand);
        }

        // Спавним новую
        HandData selectedHand = availableHands[index];
        if (selectedHand.handPrefab != null && rightHandSpawnPoint != null)
        {
            currentRightHand = Instantiate(selectedHand.handPrefab, rightHandSpawnPoint.position, rightHandSpawnPoint.rotation);
            currentRightHand.transform.SetParent(rightHandSpawnPoint);
            currentRightHand.transform.localPosition = Vector3.zero;
            currentRightHand.transform.localRotation = Quaternion.identity;
            
            currentRightHandIndex = index;
            Debug.Log($"Надета правая рука: {selectedHand.handName}");
        }
    }

    /// <summary>
    /// Получить данные текущей правой руки (полезно для проверки способностей)
    /// </summary>
    public HandData GetCurrentRightHandData()
    {
        if (availableHands.Count > 0 && currentRightHandIndex < availableHands.Count)
        {
            return availableHands[currentRightHandIndex];
        }
        return null;
    }
}
