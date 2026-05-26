# Ktadoj — единый проект C# / Blazor

Объединяет все задания: форма (KT-16), To-Do List, график продаж (lazy load), чат SignalR с cookie и JWT.

## Запуск

```bash
cd src/Ktadoj.Web/Ktadoj.Web
dotnet run
```

Откройте URL из консоли (обычно `https://localhost:7xxx`).

## Структура

| Проект | Назначение |
|--------|------------|
| `Ktadoj.Web` | Сервер, auth API, SignalR hub, страницы |
| `Ktadoj.Web.Client` | WASM-клиент, страница `/sales` с lazy load |
| `Ktadoj.SalesChart` | Отложенная сборка с `SalesChartComponent` |

## Маршруты

- `/` — форма KT-16 (`FormComponent.razor`)
- `/todo` — To-Do List
- `/sales` — график (кнопка загрузки отложенной сборки)
- `/register`, `/login`, `/login-jwt`, `/logout`
- `/chat` — защищённый SignalR-чат

## Отчёт

См. [OTCHET.md](OTCHET.md) — описание, ссылки на код, места для скриншотов.
