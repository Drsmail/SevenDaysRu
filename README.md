# SevenDaysRu

[![Release](https://img.shields.io/github/v/release/Drsmail/SevenDaysRu?include_prereleases&label=Release&color=ec4899)](https://github.com/Drsmail/SevenDaysRu/releases)
[![Downloads](https://img.shields.io/github/downloads/Drsmail/SevenDaysRu/total?label=Downloads&color=3b82f6)](https://github.com/Drsmail/SevenDaysRu/releases)
[![Build](https://github.com/Drsmail/SevenDaysRu/actions/workflows/release.yml/badge.svg)](https://github.com/Drsmail/SevenDaysRu/actions/workflows/release.yml)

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

Требуется только .NET SDK — файлы игры для компиляции не нужны (зависимости подтягиваются из публичных NuGet-источников и минимальных стабов в `stubs/`).

```bash
dotnet build -c Release
```

*(Опционально, для автодеплоя в локальную игру и запуска из IDE)*: скопируйте `Directory.Build.props.example` → `Directory.Build.props` и `Properties/launchSettings.json.example` → `Properties/launchSettings.json`, указав путь к папке `game`. Тогда при сборке `SevenDaysRu.dll`, `ru.json` и `textures/*.png` будут автоматически копироваться в `$(GameDir)\BepInEx\plugins\SevenDaysRu\`.

## Структура проекта

- `Plugin.cs` — точка входа BepInEx.
- `FontPatch.cs` — подключение кириллического шрифта.
- `TexturePatch.cs` — подмена локализованных спрайтов и кнопок UI.
- `SelfInsert.cs` — подпись версии русификатора в углу главного меню.
- `stubs/` — минимальные reference-only стабы типов Unity и игры для чистой сборки в CI.
- `textures/` — переведённые UI-текстуры (`title_ru.png`, `config_ru.png`, `credits_ru.png`).
- `translations/` — исходные строки (`source_en_zh.json`), глоссарий (`glossary.md`), перевод (`ru.json`) и таблица для вычитки (`review_ru.tsv`).
- `scripts/extract_strings.py` — скрипт извлечения строк из бандлов игры.
- `.github/workflows/release.yml` — облачная сборка релиза (BepInEx + unstripped corlibs + криптографическая аттестация `actions/attest`).

## Удаление

Удалите из папки `game` файлы `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` и папки `BepInEx`, `unstripped_corlib`.

## Обратная связь

Если вы нашли опечатку, баг или кривую вёрстку — откройте Issue в этом репозитории.

---

Перевод и разработка мода: **Dr_smail**
