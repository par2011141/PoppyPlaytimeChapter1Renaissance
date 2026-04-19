# 🚀 БЫСТРЫЙ СТАРТ: GrabPack за 5 минут

Если не хочешь читать полную инструкцию, вот минимальные шаги:

## 1️⃣ Скрипты уже готовы!
Все 4 скрипта находятся в `/workspace/Assets/Scripts/GrabPack/`:
- ✅ HandData.cs
- ✅ GrabPackManager.cs  
- ✅ HandSelectionMenu.cs
- ✅ HandButton.cs

## 2️⃣ Создай префабы рук
1. Возьми свою 3D модель синей левой руки → создай префаб `LeftHand_Blue`
2. Возьми 3D модель правой руки → создай префаб `RightHand_Red`

## 3️⃣ Создай данные руки
1. В Project окне: **ПКМ → Create → GrabPack → Hand Data**
2. Назови `Hand_Red`
3. В поле **Hand Prefab** перетащи `RightHand_Red`

## 4️⃣ Настрой сцену
1. Создай пустой объект `GrabPack`
2. Добавь компонент **GrabPackManager**
3. Заполни:
   - **Left Hand Spawn Point** - создай пустой объект слева от игрока
   - **Left Hand Prefab** - перетащи `LeftHand_Blue`
   - **Right Hand Spawn Point** - создай пустой объект справа от игрока
   - **Available Hands** - нажми + и перетащи `Hand_Red`

## 5️⃣ Создай меню (упрощенно)
1. **GameObject → UI → Canvas**
2. Внутри Canvas: **UI → Panel** (назови `MenuPanel`)
3. Внутри Panel: **UI → Button** (назови `TestButton`)
4. На кнопку добавь компонент **HandButton**
5. Создай пустой объект `MenuManager`, добавь **HandSelectionMenu**
6. В **GrabPackManager** укажи **Hand Selection Menu** = `MenuManager`

## 6️⃣ Жми TAB!
Меню должно открыться! 🎉

---

📖 **Полная инструкция:** см. `Documentation/GRABPACK_GUIDE.md`
