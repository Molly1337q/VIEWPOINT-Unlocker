<div align="center">

# VIEWPOINT Unlocker

**Обход проверки лицензии для [VIEWPOINT](https://www.gta5-mods.com/scripts/viewpointv-lite) (Grand Theft Auto V)**

[![English](https://img.shields.io/badge/Lang-English-555555?style=plastic)](README.md) [![Русский](https://img.shields.io/badge/Lang-Русский-2ea44f?style=plastic)](README_RU.md)

[![ScriptHookV](https://img.shields.io/badge/GTA%20V-ScriptHookV-f39c12?style=plastic)](https://www.dev-c.com/gtav/scripthookv/)
[![SHVDN Enhanced](https://img.shields.io/badge/SHVDN-Enhanced-9b59b6?style=plastic)](https://www.gta5-mods.com/tools/script-hook-v-net-enhanced)
[![Original](https://img.shields.io/badge/Original-VIEWPOINT-e74c3c?style=plastic)](https://www.gta5-mods.com/scripts/viewpointv-lite)
[![License](https://img.shields.io/badge/License-MIT-blue?style=plastic)](LICENSE)

[![Download Release](https://img.shields.io/badge/Download-Release-2ea44f?style=plastic)](https://github.com/Molly1337q/VIEWPOINT-Unlocker/releases/download/1.0/VIEWPOINT.zip)
[![Download Source](https://img.shields.io/badge/Download-Source-0078D6?style=plastic)](https://github.com/Molly1337q/VIEWPOINT-Unlocker/archive/refs/heads/main.zip)

</div>

---

> [!NOTE]
> Файлы `VIEWPOINT.dll` и `EntropicLibrary.asi` не модифицируются. Патч применяется во время выполнения.

---

## Архитектура защиты

| Модуль | Тип компонента | Механизм проверки |
| :--- | :--- | :--- |
| `VIEWPOINT.dll` | C#-мод (ScriptHookVDotNet) | Запрашивает статус подписки у `EntropicLibrary.asi` (`ESL_IsLicensed`, `ESL_ValidateMod`, `ESL_GetLicenseState`) при инициализации и с интервалом в 1 секунду |
| `EntropicLibrary.asi` | Нативная C++ библиотека (x64) | Проверяет целостность `VIEWPOINT.dll` и собственного образа на диске через `bcrypt.dll` (`BCryptHashData`, `BCryptVerifySignature`); при несовпадении контрольных сумм работа процесса блокируется |

---

## Принцип работы обхода

`00_ViewpointUnlocker.dll` модифицирует процедуры проверки **в оперативной памяти** на первом кадре:

1. **Порядок инициализации (префикс `00_`)**
   ScriptHookVDotNet загружает и выполняет скрипты в алфавитном порядке. Префикс `00_` обеспечивает запуск `00_ViewpointUnlocker.dll` до инициализации `VIEWPOINT.dll`, предотвращая отображение окна подписки.
2. **Патч `EntropicLibrary.asi`**
   Определяет адреса экспорта `ESL_IsLicensed` и внутренней функции проверки (`+0x25660`) в памяти процесса, изменяет права доступа к страницам памяти через `VirtualProtect` (`PAGE_EXECUTE_READWRITE`) и перезаписывает пролог инструкциями `mov al, 1; ret` (`B0 01 C3`).
3. **Патч `VIEWPOINT.dll`**
   Находит метод `A.k::A()` в загруженной сборке `VIEWPOINT`, инициирует JIT-компиляцию через `RuntimeHelpers.PrepareMethod`, получает указатель на скомпилированный код через `GetFunctionPointer()` и перезаписывает его инструкциями `mov al, 1; ret`.

---

## Структура каталогов

```text
VIEWPOINT_Unlocked/
├── Script/
│   ├── EntropicLibrary.asi
│   └── scripts/
│       ├── 00_ViewpointUnlocker.dll
│       ├── Newtonsoft.Json.dll
│       ├── VIEWPOINT.dll
│       └── VIEWPOINT/
├── Source/
│   └── ViewpointUnlocker.cs
├── README.md
└── README_RU.md
```

---

## Требования и установка

1. Установите необходимые зависимости в корневой каталог `Grand Theft Auto V`:
   - [ScriptHookV](https://www.dev-c.com/gtav/scripthookv/) (Legacy)
   - [Script Hook V .NET Enhanced](https://www.gta5-mods.com/tools/script-hook-v-net-enhanced) (Enhanced)
2. Скопируйте содержимое каталога `Script\` в корневой каталог `Grand Theft Auto V`, подтвердив замену файлов при необходимости.
3. Запустите Grand Theft Auto V.

> [!NOTE]
> На версии **GTA V Enhanced** не тестировалось.

---

## Сборка из исходного кода

1. Поместите [`ScriptHookVDotNet3.dll`](https://github.com/scripthookvdotnet/scripthookvdotnet) в корень репозитория (или укажите полный путь к ней в `/reference`).
2. Выполните команду из корня репозитория:

```cmd
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:library /platform:x64 /optimize+ /reference:"ScriptHookVDotNet3.dll" /out:"00_ViewpointUnlocker.dll" "Source\ViewpointUnlocker.cs"
```

3. Скопируйте полученный `00_ViewpointUnlocker.dll` в `Grand Theft Auto V\scripts\`.
