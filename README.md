# NeuralHub — промпт-площадка с AI

![.NET](https://img.shields.io/badge/.NET-10-purple)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-blue)
![SQLite](https://img.shields.io/badge/SQLite-EF_Core-green)

Веб-приложение на **ASP.NET Core MVC**: несколько пользователей общаются в **одной общей ленте** с нейросетью. Каждый вопрос подписан автором.

## Скриншоты

Добавьте скриншоты в папку `screenshots/` перед сдачей задания.

## Возможности

- Вход по имени без пароля (сессии)
- Общая лента вопросов и ответов
- Фильтр «Только мои вопросы»
- Удаление своих сообщений
- История в SQLite
- Поддержка AI: **Ollama**, YandexGPT, DeepSeek, Gemini, Demo
- Современный UI с анимациями

## Требования

- [.NET SDK 10](https://dotnet.microsoft.com/download) или новее
- Для умных ответов: [Ollama](https://ollama.com) + `ollama pull qwen2.5:3b`

## Быстрый старт

```bash
git clone https://github.com/ВАШ_ЛОГИН/NeuralHub.git
cd NeuralHub
dotnet run
```

Откройте адрес из консоли (например `https://localhost:7062`).

### Ollama (рекомендуется для России)

```bash
ollama pull qwen2.5:3b
```

В `appsettings.Development.json` уже настроено:

```json
"Ai": { "Provider": "Ollama" },
"Ollama": { "Model": "qwen2.5:3b" }
```

## Настройка AI

| Режим | Provider | Нужен ключ? |
|-------|----------|-------------|
| Ollama (локально) | `Ollama` | Нет |
| Демо (заглушка) | `Demo` | Нет |
| YandexGPT | `Yandex` | Да, [Yandex Cloud](https://console.yandex.cloud) |
| DeepSeek | `DeepSeek` | Да |
| Gemini | `Gemini` | Да |

## Структура проекта

```
Controllers/     Account, Chat, Home
Services/        Ollama, YandexGPT, DeepSeek, Gemini, Demo
Data/            AppDbContext (SQLite)
Views/           Razor-шаблоны
wwwroot/         CSS, JS, изображения
```

## Автор

**Melimba**

- Telegram: [@Melimba](https://t.me/Melimba)
- ВКонтакте: [vk.com/melimba](https://vk.com/melimba)

## Лицензия

Учебный проект. Свободное использование.
