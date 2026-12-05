# ClockApp — лабораторная 2 (часы), .NET MAUI

Цифровые часы на семисегментном индикаторе. Все цифры рисуются графическими
примитивами (`FillRoundedRectangle`, `FillCircle`), без `Label` и других текстовых компонентов.

Дополнительная функция: секундомер. Рядом с ним отображается тот же компонент часов.

## Структура

| Файл | Назначение |
|---|---|
| `Controls/SegmentDisplay.cs` | рисует строку вида `12:34:56` семисегментными цифрами |
| `Controls/ClockView.cs` | компонент «Часы»: сам обновляется раз в 100 мс |
| `MainPage.xaml` / `.cs` | страница: часы, секундомер, кнопки «Старт/Стоп» и «Сброс» |
| `.github/workflows/build.yml` | сборка APK на GitHub Actions (windows-latest) |

## Как создать проект с нуля

Шаблон MAUI содержит иконки, манифест и платформенные файлы, поэтому проект
создаётся командой, а наши файлы кладутся поверх.

```
dotnet workload install maui
mkdir lab2 && cd lab2
dotnet new maui -n ClockApp -o . --framework net8.0
dotnet new gitignore
```

Затем:
1. Скопируйте папку `Controls/` в корень проекта.
2. Замените файлы `MainPage.xaml` и `MainPage.xaml.cs` на наши.
3. Создайте папку `.github/workflows/` и положите туда `build.yml`.

Если ваш проект называется не `ClockApp`, замените имя в `build.yml`
(`ClockApp.csproj`) и в `MainPage.xaml` (`clr-namespace:ClockApp.Controls`, `x:Class`).

## Запуск

- Android-эмулятор или телефон: `dotnet build -t:Run -f net8.0-android`
- Быстрый просмотр на Mac: `dotnet build -t:Run -f net8.0-maccatalyst`

## Сборка на GitHub

1. Создайте репозиторий на GitHub и отправьте проект:
   ```
   git init
   git add .
   git commit -m "Clock app"
   git branch -M main
   git remote add origin https://github.com/ЛОГИН/ИМЯ_РЕПО.git
   git push -u origin main
   ```
2. Откройте вкладку **Actions**: сборка запустится сама после пуша.
3. Готовый APK: Actions → нужный запуск → **Artifacts → ClockApp-apk**.
4. Чтобы APK был в **Releases** и скачивался без входа в GitHub:
   ```
   git tag v1.0
   git push origin v1.0
   ```
