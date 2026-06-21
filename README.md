# Chronicles of Riasania

3D survival shooter на Unity 2022.3 (URP). Процедурная генерация мира, волны врагов, система улучшений и сохранений.

## Требования

- Unity **2022.3.62f3** (или совместимая 2022.3 LTS)
- Windows 64-bit (целевая платформа сборки)

## Запуск

1. Клонировать репозиторий.
2. Открыть папку проекта в Unity Hub.
3. Открыть сцену `Assets/MainMenu.unity` или `Assets/RiasaniaScene.unity`.
4. Нажать Play.

## Сборка

В редакторе: **Build → Windows 64-bit** (скрипт `Assets/Editor/BuildPlayer.cs`).

## Структура

| Папка / файл | Назначение |
|---|---|
| `Assets/ForestRisGenerator*.cs` | Процедурная генерация мира |
| `Assets/PlayerController*.cs` | Управление игроком |
| `Assets/Enemy*.cs`, `EnemySpawner*.cs` | Враги и волны |
| `Assets/GameSaveManager.cs` | Сохранение и загрузка |
| `Assets/LayerCulling.cs` | Туман, пикселизация, UI-камера |

## Лицензия

Учебный проект (ВКР). Использование — по согласованию с автором.
