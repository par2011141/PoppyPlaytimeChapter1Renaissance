using UnityEngine;

[CreateAssetMenu(fileName = "NewHand", menuName = "GrabPack/Hand Data")]
public class HandData : ScriptableObject
{
    public string handName; // Название руки (например, "Green Hand", "Gold Hand")
    public GameObject handPrefab; // Префаб 3D модели руки
    public Color handColor; // Цвет (если нужно менять материал программно)
    
    // Сюда можно добавить уникальные свойства для каждой руки позже
    // например: float pullForce, bool canShootElectricity и т.д.
}
