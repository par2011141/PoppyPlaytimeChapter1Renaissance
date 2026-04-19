using UnityEngine;

[CreateAssetMenu(fileName = "NewHand", menuName = "GrabPack/Hand Data", order = 1)]
public class HandData : ScriptableObject
{
    [Header("Основная информация")]
    public string handName = "Новая рука";
    public Sprite handIcon; // Иконка для меню (опционально)
    
    [Header("3D Модель руки")]
    public GameObject handPrefab; // Префаб твоей 3D модели руки
    
    [Header("Настройки")]
    public Color handColor = Color.white; // Цвет руки (если нужно)
    public float grabRange = 5f; // Дальность захвата
    public float grabForce = 10f; // Сила захвата
    
    [TextArea(3, 5)]
    public string description = "Описание способности этой руки";
}
