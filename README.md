# SevenDaysRu

Русская локализация для визуальной новеллы **The seven days i spent with you** (`我与你共度的七日`, Steam AppID `3946810`), выполненная в виде мода на **BepInEx 5 + Harmony**.

## Что переведено

- **Все диалоги в игре** — весь сюжетный текст, выборы и интерфейс.
- **Некоторые элементы UI, лого игры** — логотип главного меню, кнопки меню, экран настроек и финальные титры.

## Установка (для игроков)

1. Скачайте последний архив `SevenDaysRu_v1.0.zip` на вкладке **Releases**.
2. Откройте папку с игрой в Steam: *ПКМ по игре → Управление → Показать локальные файлы*.
3. Перейдите в подпапку `game` (где лежит `The seven days i spent with you.exe`).
4. Распакуйте содержимое архива прямо в папку `game` (с заменой, если спросит).
5. Запустите игру — русский язык заработает автоматически.

## Сборка из исходников

Требуется установленная игра (с BepInEx 5) и .NET SDK.

1. Скопируйте шаблоны конфигурации и укажите в них путь к папке `game`:
   - `Directory.Build.props.example` → `Directory.Build.props`
   - `Properties/launchSettings.json.example` → `Properties/launchSettings.json`
2. Соберите проект:
   ```bash
   dotnet build -c Release
   ```
   При сборке `SevenDaysRu.dll`, `ru.json` и `textures/*.png` автоматически копируются в `$(GameDir)\BepInEx\plugins\SevenDaysRu\`.

## Структура проекта

- `Plugin.cs` — точка входа BepInEx
- `FontPatch.cs` — подключение кириллического шрифта.
- `TexturePatch.cs` — подмена локализованных спрайтов.
- `SelfInsert.cs` — подпись версии русификатора в углу главного меню.
- `textures/` — переведённые UI-текстуры (`title_ru.png`, `config_ru.png`, `credits_ru.png`).
- `translations/` — исходные строки (`source_en_zh.json`), глоссарий (`glossary.md`), перевод (`ru.json`) и таблица для вычитки (`review_ru.tsv`).
- `scripts/extract_strings.py` — скрипт извлечения строк из бандлов игры.

## Удаление

Удалите из папки `game` файлы `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` и папки `BepInEx`, `unstripped_corlib`.

## Обратная связь

Если вы нашли опечатку, баг или кривую вёрстку — откройте Issue в этом репозитории.

---

Перевод и разработка мода: **Dr_smail**
