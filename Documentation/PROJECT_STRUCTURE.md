# 📁 Структура проекта GrabPack

```
/workspace/
│
├── Assets/
│   ├── Scripts/
│   │   └── GrabPack/
│   │       ├── HandData.cs           # Данные о каждой руке (ScriptableObject)
│   │       ├── GrabPackManager.cs    # Главный менеджер системы
│   │       ├── HandSelectionMenu.cs  # Логика меню выбора рук
│   │       └── HandButton.cs         # Логика кнопки руки в меню
│   │
│   ├── ScriptableObjects/
│   │   └── Hands/                    # Сюда создавать HandData файлы
│   │       └── (здесь будут ваши Hand_Red.asset, Hand_Green.asset и т.д.)
│   │
│   ├── Prefabs/
│   │   ├── Hands/                    # Префабы 3D моделей рук
│   │   │   ├── LeftHand_Blue.prefab  # Синяя левая рука (неизменяемая)
│   │   │   ├── RightHand_Red.prefab  # Красная правая рука
│   │   │   └── ...                   # Другие руки
│   │   └── UI/
│   │       └── HandButtonTemplate.prefab  # Префаб кнопки для меню
│   │
│   ├── Models/
│   │   └── Hands/                    # Исходные 3D модели рук
│   │       └── (ваши .fbx, .obj файлы)
│   │
│   └── Sprites/
│       └── HandIcons/                # Иконки для кнопок меню (опционально)
│
└── Documentation/
    ├── GRABPACK_GUIDE.md             # ПОЛНЫЙ ГАЙД (читай в первую очередь!)
    ├── QUICK_START.md                # Быстрый старт за 5 минут
    └── PROJECT_STRUCTURE.md          # Этот файл
```

## 🎯 Краткое описание файлов

### Скрипты:
| Файл | Описание |
|------|----------|
| **HandData.cs** | Шаблон для создания данных о руках через ScriptableObject |
| **GrabPackManager.cs** | Управляет спавном рук, переключением, открытием меню |
| **HandSelectionMenu.cs** | Отвечает за отображение и анимацию меню выбора |
| **HandButton.cs** | Обрабатывает клики по кнопкам в меню |

### Что где создавать:
- **HandData файлы** → `Assets/ScriptableObjects/Hands/` (ПКМ → Create → GrabPack → Hand Data)
- **Префабы рук** → `Assets/Prefabs/Hands/` (перетащить модель из сцены)
- **Префаб кнопки** → `Assets/Prefabs/UI/` (создать кнопку, настроить, сохранить как префаб)

## 📖 Порядок чтения документации:
1. **QUICK_START.md** - если хочешь быстро попробовать
2. **GRABPACK_GUIDE.md** - полная пошаговая инструкция со скриншотами (текстовыми)
3. **PROJECT_STRUCTURE.md** - этот файл, для понимания структуры

Удачи! 🚀
