<div align="center">

# VIEWPOINT Unlocker

**License verification bypass for [VIEWPOINT](https://www.gta5-mods.com/scripts/viewpointv-lite) (Grand Theft Auto V)**

[![English](https://img.shields.io/badge/Lang-English-2ea44f?style=plastic)](README.md) [![Русский](https://img.shields.io/badge/Lang-Русский-555555?style=plastic)](README_RU.md)

[![ScriptHookV](https://img.shields.io/badge/GTA%20V-ScriptHookV-f39c12?style=plastic)](https://www.dev-c.com/gtav/scripthookv/)
[![SHVDN Enhanced](https://img.shields.io/badge/SHVDN-Enhanced-9b59b6?style=plastic)](https://www.gta5-mods.com/tools/script-hook-v-net-enhanced)
[![Original](https://img.shields.io/badge/Original-VIEWPOINT-e74c3c?style=plastic)](https://www.gta5-mods.com/scripts/viewpointv-lite)
[![License](https://img.shields.io/badge/License-MIT-blue?style=plastic)](LICENSE)

[![Download Release](https://img.shields.io/badge/Download-Release-2ea44f?style=plastic)](https://github.com/Molly1337q/VIEWPOINT-Unlocker/releases/download/1.0/VIEWPOINT.zip)
[![Download Source](https://img.shields.io/badge/Download-Source-0078D6?style=plastic)](https://github.com/Molly1337q/VIEWPOINT-Unlocker/archive/refs/heads/main.zip)

</div>

---

> [!NOTE]
> `VIEWPOINT.dll` and `EntropicLibrary.asi` remain unmodified. All verification routines are patched at runtime.

---

## Protection Architecture

| Module | Component Type | Verification Mechanism |
| :--- | :--- | :--- |
| `VIEWPOINT.dll` | Managed assembly (ScriptHookVDotNet) | Queries `EntropicLibrary.asi` (`ESL_IsLicensed`, `ESL_ValidateMod`, `ESL_GetLicenseState`) upon initialization and at 1-second intervals |
| `EntropicLibrary.asi` | Native x64 C++ library | Performs on-disk integrity verification of `VIEWPOINT.dll` and itself via `bcrypt.dll` (`BCryptHashData`, `BCryptVerifySignature`); any on-disk modification halts execution |

---

## Bypass Mechanism

`00_ViewpointUnlocker.dll` patches the verification routines **in memory** during the first frame:

1. **Execution Order (`00_` prefix)**
   ScriptHookVDotNet initializes and executes scripts in alphabetical order. The `00_` prefix ensures `00_ViewpointUnlocker.dll` executes prior to `VIEWPOINT.dll`, preventing the subscription prompt from appearing.
2. **Patch `EntropicLibrary.asi`**
   Resolves `ESL_IsLicensed` and the internal validation routine (`+0x25660`) in process memory, adjusts page protection via `VirtualProtect` (`PAGE_EXECUTE_READWRITE`), and overwrites their prologues with `mov al, 1; ret` (`B0 01 C3`).
3. **Patch `VIEWPOINT.dll`**
   Locates `A.k::A()` in the loaded `VIEWPOINT` assembly, enforces JIT compilation via `RuntimeHelpers.PrepareMethod`, retrieves the native entry point via `GetFunctionPointer()`, and overwrites it with `mov al, 1; ret`.

---

## Directory Structure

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

## Requirements & Installation

1. Install the required dependencies into the `Grand Theft Auto V` root directory:
   - [ScriptHookV](https://www.dev-c.com/gtav/scripthookv/) (Legacy)
   - [Script Hook V .NET Enhanced](https://www.gta5-mods.com/tools/script-hook-v-net-enhanced) (Enhanced)
2. Copy the contents of `Script\` into the `Grand Theft Auto V` root directory, overwriting existing files if prompted.
3. Launch Grand Theft Auto V.

> [!NOTE]
> Not tested on **GTA V Enhanced**.

---

## Building from Source

1. Place [`ScriptHookVDotNet3.dll`](https://github.com/scripthookvdotnet/scripthookvdotnet) in the repository root (or specify its full path in `/reference`).
2. Run the following command from the repository root:

```cmd
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:library /platform:x64 /optimize+ /reference:"ScriptHookVDotNet3.dll" /out:"00_ViewpointUnlocker.dll" "Source\ViewpointUnlocker.cs"
```

3. Copy the compiled `00_ViewpointUnlocker.dll` into `Grand Theft Auto V\scripts\`.
