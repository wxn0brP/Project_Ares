# Project Ares

Aplikacja desktopowa dla Windows w C# i .NET 8.

## Wymagania

- Windows 10+
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)

## Instalacja

Pobierz i uruchom [Ares_Launcher.exe](https://aresconfig.ct8.pl/Ares_Launcher.exe).

Alternatywnie: [pełna paczka ZIP](https://github.com/wxn0brP/Project_Ares/releases/download/nightly/Project_Ares-nightly-win-x64.zip).

## Budowanie

```powershell
dotnet build Ares.sln -c Release
./scripts/package.ps1 -Configuration Release -Version nightly
```
