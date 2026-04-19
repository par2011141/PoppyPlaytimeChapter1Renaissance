# Инструкция по настройке GrabPack системы для Poppy Playtime Fan Game

## 📦 Что включено в систему:

1. **HandData.cs** - ScriptableObject для создания данных о каждой руке
2. **GrabPackManager.cs** - Основной менеджер, управляющий руками
3. **HandSelectionMenu.cs** - Меню выбора рук (как в оригинале)
4. **HandButton.cs** - Компонент кнопки для меню выбора

---

## 🔧 Шаг 1: Создание ScriptableObject для рук

### Для каждой руки (синяя, зелёная, фиолетовая и т.д.):

1. В Unity нажмите **Right Click** в Project окне
2. Выберите **Create → GrabPack → Hand Data**
3. Назовите файл (например: `BlueHand`, `GreenHand`, `PurpleHand`)
4. В Inspector заполните поля:
   - **Hand Name**: Название (например, "Blue Hand", "Green Hand")
   - **Hand Prefab**: Перетащите сюда префаб 3D модели руки
   - **Hand Color**: Цвет (опционально)

💡 **Чтобы добавить новую руку в будущем:** просто создайте новый Hand Data через то же меню!

---

## 🎮 Шаг 2: Настройка сцены

### 2.1 Создайте пустой GameObject для менеджера:

1. Создайте пустой объект: **Right Click в Hierarchy → Create Empty**
2. Назовите его `GrabPackSystem`
3. Добавьте компонент **GrabPackManager**

### 2.2 Настройте GrabPackManager:

В Inspector найдите компонент GrabPackManager и заполните:

**Левая рука (Синяя - неизменная):**
- **Left Hand Spawn Point**: Создайте пустой дочерний объект на месте где должна быть левая рука, перетащите сюда
- **Default Blue Hand Prefab**: Перетащите префаб синей руки (или HandData с синей рукой)

**Правая рука (Сменяемые):**
- **Right Hand Spawn Point**: Создайте пустой дочерний объект на месте где должна быть правая рука, перетащите сюда
- **Available Hands**: Нажмите **+** чтобы добавить слоты, перетащите ВСЕ созданные Hand Data (включая синюю, если хотите)

---

## 🖥️ Шаг 3: Создание UI меню выбора рук

### 3.1 Создайте Canvas:

1. **Right Click в Hierarchy → UI → Canvas**
2. Назовите `GrabPackCanvas`
3. В Canvas Scaler установите **UI Scale Mode** → **Scale With Screen Size**

### 3.2 Создайте панель меню:

1. **Right Click на Canvas → UI → Panel**
2. Назовите `HandSelectionPanel`
3. Настройте позицию и размер (сделайте её видимой в нужном месте экрана)
4. **Отключите галочку** у Panel чтобы она была неактивна по умолчанию

### 3.3 Создайте контейнер для кнопок:

1. **Right Click на HandSelectionPanel → UI → Panel**
2. Назовите `HandsListContainer`
3. Растяните на всю область панели
4. Добавьте компонент **Vertical Layout Group**:
   - Child Force Width: ✅
   - Child Force Height: ✅
   - Spacing: 5 (или по вкусу)
5. Добавьте компонент **Content Size Fitter**:
   - Vertical Fit: Preferred Size

### 3.4 Создайте префаб кнопки:

1. **Right Click в Hierarchy (вне Canvas) → UI → Button**
2. Назовите `HandButtonPrefab`
3. Настройте внешний вид (цвета, размеры)
4. Внутри кнопки найдите `Text` объект и переименуйте в `HandNameText`
5. Добавьте компонент **HandButton** на сам объект кнопки
6. В компоненте HandButton перетащите:
   - **Hand Name Text**: перетащите объект HandNameText
   - **Select Button**: должно подхватиться автоматически
7. **Сделайте префабом**: перетащите `HandButtonPrefab` из Hierarchy в папку Projects → Prefabs
8. Удалите кнопку из сцены (она теперь как префаб)

---

## ⚙️ Шаг 4: Настройка HandSelectionMenu

1. Создайте пустой GameObject `UIManager` или используйте существующий
2. Добавьте компонент **HandSelectionMenu**
3. Заполните поля:
   - **Grab Pack Manager**: перетащите объект с GrabPackManager
   - **Hand Selection Panel**: перетащите HandSelectionPanel
   - **Hands List Container**: перетащите HandsListContainer
   - **Hand Button Prefab**: перетащите префаб HandButtonPrefab

---

## 🎯 Как использовать в игре:

### Управление:
- **Tab** - открыть/закрыть меню выбора рук
- **Колесико мыши вверх/вниз** - быстрое переключение рук (когда меню закрыто)
- **Стрелки влево/вправо** - переключение рук (когда меню закрыто)
- **Клик по кнопке в меню** - выбрать конкретную руку

---

## ➕ Как добавить новую руку в будущем:

1. Создайте 3D модель руки и сделайте из неё префаб
2. **Right Click в Project → Create → GrabPack → Hand Data**
3. Заполните данные (название, префаб)
4. В Inspector найдите объект с **GrabPackManager**
5. В списке **Available Hands** нажмите **+** и добавьте новый Hand Data
6. Готово! Новая рука появится в меню выбора

---

## 💡 Советы:

- Левая рука всегда синяя и не меняется (как в оригинале)
- Правую руку можно менять бесконечно
- В HandData можно добавить уникальные свойства для каждой руки (сила, скорость, специальные способности)
- Меню работает как в оригинальной игре - быстро и удобно

---

## 🐛 Troubleshooting:

**Руки не появляются?**
- Проверьте что все префабы назначены в Inspector
- Проверьте что Spawn Points созданы и назначены

**Меню не открывается?**
- Убедитесь что HandSelectionPanel был неактивен в начале
- Проверьте что все ссылки в HandSelectionMenu заполнены

**Кнопки не создаются?**
- Проверьте что на префабе кнопки есть компонент HandButton
- Проверьте что HandsListContainer имеет Vertical Layout Group

Удачи в создании фан-игры! 🎮✨
