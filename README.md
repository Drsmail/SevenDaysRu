<p align="center">
  <img src="textures/title_ru.png" width="580" alt="SevenDaysRu" />
</p>

<p align="center">
  <a href="https://github.com/Drsmail/SevenDaysRu/releases"><img src="https://img.shields.io/github/v/release/Drsmail/SevenDaysRu?include_prereleases&label=Release&color=ec4899" alt="Release" /></a>
  <a href="https://github.com/Drsmail/SevenDaysRu/releases"><img src="https://img.shields.io/github/downloads/Drsmail/SevenDaysRu/total?label=Downloads&color=3b82f6" alt="Downloads" /></a>
  <a href="https://github.com/Drsmail/SevenDaysRu/actions/workflows/release.yml"><img src="https://img.shields.io/github/actions/workflow/status/Drsmail/SevenDaysRu/release.yml?label=Build%20%26%20Release" alt="Build & Release" /></a>
</p>

<p align="center">
  Русская локализация для визуальной новеллы <strong>The seven days i spent with you</strong> (<code>我与你共度的七日</code>, Steam AppID <code>3946810</code>) на базе <strong>BepInEx 5 + Harmony</strong>.
</p>

## Что переведено

| Главное меню | Диалоги |
| :---: | :---: |
| ![Главное меню](docs/menu.jpg) | ![Диалоги](docs/dialogue.jpg) |

## Установка

1. Скачайте последний архив `SevenDaysRu_v*.zip` на вкладке [**Releases**](https://github.com/Drsmail/SevenDaysRu/releases).
2. Откройте папку с игрой в Steam: *ПКМ по игре → Управление → Показать локальные файлы*.
3. Перейдите в подпапку `game` (где лежит `The seven days i spent with you.exe`).
4. Распакуйте содержимое архива прямо в `game` и запустите игру.

> [!IMPORTANT]
> Распаковывать архив нужно именно в подпапку `game/` (рядом с `.exe`), а не в корневую папку игры.

> [!TIP]
> Перевод работает при **любом** выбранном языке в настройках игры — ничего переключать не нужно.

<details>
<summary>Проверка подлинности архива (безопасность)</summary>

Каждый релиз собирается **полностью в облаке GitHub Actions** (`ubuntu-latest`) без ручной упаковки на чьём-либо компьютере:
- `SevenDaysRu.dll` компилируется напрямую из открытого кода этого репозитория.
- Зависимости (`BepInEx 5` и `Unity unstripped corlibs`) загружаются напрямую с официальных релизов GitHub и `unity.bepinex.dev`.
- К каждому релизу прикладывается файл контрольных сумм `SHA256SUMS.txt` и криптографическая подпись **SLSA Build Provenance** от GitHub (`actions/attest`).

Проверить подлинность скачанного архива можно одной командой через [GitHub CLI](https://cli.github.com/):

```bash
gh attestation verify SevenDaysRu_v1.0.0.zip --repo Drsmail/SevenDaysRu
```

Полный прозрачный лог каждой сборки всегда открыт во вкладке [**Actions**](https://github.com/Drsmail/SevenDaysRu/actions).

</details>

<details>
<summary>Сборка из исходников</summary>

Сборка на чистом **.NET SDK**:

```bash
dotnet build -c Release
```

*(Опционально, для автодеплоя в локальную игру)*: скопируйте `Directory.Build.props.example` → `Directory.Build.props` и `Properties/launchSettings.json.example` → `Properties/launchSettings.json`, указав путь к папке `game`.

</details>

<details>
<summary>Удаление русификатора</summary>

Удалите из папки `game` файлы `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` и папки `BepInEx`, `unstripped_corlib`.

</details>

---

<p align="center">
  Нашли опечатку или баг? Откройте <a href="https://github.com/Drsmail/SevenDaysRu/issues"><strong>Issue</strong></a> · Перевод и разработка мода: <strong>Dr_smail</strong>
</p>
