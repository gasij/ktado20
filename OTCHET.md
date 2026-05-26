# Отчёт по практическим заданиям Ktadoj

**Проект:** единое решение `Ktadoj.slnx`  
**Стек:** ASP.NET Core 10, Blazor Web App (Server + WebAssembly), SignalR, Cookie + JWT

> **Скриншоты:** после запуска (`dotnet run` в `src/Ktadoj.Web/Ktadoj.Web`) сделайте снимки экрана для каждого раздела ниже и вставьте в отчёт (PDF/Word) или в папку `screenshots/`.

---

## 1. KT-16 — обработка событий в Blazor

**Задача:** форма с именем, возрастом, полом; отображение введённых данных; кнопка сброса.

| Элемент | Файл |
|---------|------|
| Компонент формы | [`src/Ktadoj.Web/Ktadoj.Web/Components/FormComponent.razor`](src/Ktadoj.Web/Ktadoj.Web/Components/FormComponent.razor) |
| Главная страница | [`src/Ktadoj.Web/Ktadoj.Web/Components/Pages/Home.razor`](src/Ktadoj.Web/Ktadoj.Web/Components/Pages/Home.razor) |

**События:** `@oninput` для имени и возраста, `@onchange` для пола, `@onclick` для сброса.

**Скриншот:** главная страница `/` с заполненной формой и блоком «Введённые данные».

---

## 2. To-Do List

| Элемент | Файл |
|---------|------|
| Страница списка | [`src/Ktadoj.Web/Ktadoj.Web/Components/Pages/Todo.razor`](src/Ktadoj.Web/Ktadoj.Web/Components/Pages/Todo.razor) |
| Пункт меню | [`src/Ktadoj.Web/Ktadoj.Web/Components/Layout/NavMenu.razor`](src/Ktadoj.Web/Ktadoj.Web/Components/Layout/NavMenu.razor) |

**Функции:** добавление, отметка выполненной, удаление, счётчик выполненных.

**Скриншот:** `/todo` с несколькими задачами.

---

## 3. График продаж (отложенная сборка)

| Элемент | Файл |
|---------|------|
| Сборка графика | [`src/Ktadoj.SalesChart/SalesChartComponent.razor`](src/Ktadoj.SalesChart/SalesChartComponent.razor) |
| Lazy load страница | [`src/Ktadoj.Web/Ktadoj.Web.Client/Pages/Sales.razor`](src/Ktadoj.Web/Ktadoj.Web.Client/Pages/Sales.razor) |
| Настройка lazy load | [`src/Ktadoj.Web/Ktadoj.Web.Client/Ktadoj.Web.Client.csproj`](src/Ktadoj.Web/Ktadoj.Web.Client/Ktadoj.Web.Client.csproj) (`BlazorWebAssemblyLazyLoad`) |

**Проверка:** открыть `/sales` → нажать «Загрузить график» → появится столбчатая диаграмма.

**Скриншот:** страница до и после загрузки сборки.

---

## 4. Аутентификация по cookie + защищённый чат SignalR

| Элемент | Файл |
|---------|------|
| Настройка auth | [`src/Ktadoj.Web/Ktadoj.Web/Program.cs`](src/Ktadoj.Web/Ktadoj.Web/Program.cs) |
| API регистрация/вход | [`src/Ktadoj.Web/Ktadoj.Web/Controllers/AuthController.cs`](src/Ktadoj.Web/Ktadoj.Web/Controllers/AuthController.cs) |
| Hub чата | [`src/Ktadoj.Web/Ktadoj.Web/Hubs/ChatHub.cs`](src/Ktadoj.Web/Ktadoj.Web/Hubs/ChatHub.cs) |
| Страница чата (WASM) | [`src/Ktadoj.Web/Ktadoj.Web.Client/Pages/Chat.razor`](src/Ktadoj.Web/Ktadoj.Web.Client/Pages/Chat.razor) |
| Вход cookie | [`src/Ktadoj.Web/Ktadoj.Web/Components/Pages/Login.razor`](src/Ktadoj.Web/Ktadoj.Web/Components/Pages/Login.razor) |

**Проверка:**
1. `/register` — создать пользователя  
2. `/login` — войти (cookie)  
3. `/chat` — отправить сообщение  

Hub: `/hubs/chat` с `[Authorize]` и `.RequireAuthorization()`.

**Скриншот:** регистрация, вход, чат с сообщениями.

---

## 5. JWT-токены (шифрование подписи HMAC-SHA256) + SignalR

| Элемент | Файл |
|---------|------|
| Генерация JWT | [`src/Ktadoj.Web/Ktadoj.Web/Services/JwtTokenService.cs`](src/Ktadoj.Web/Ktadoj.Web/Services/JwtTokenService.cs) |
| Ключи в конфиге | [`src/Ktadoj.Web/Ktadoj.Web/appsettings.json`](src/Ktadoj.Web/Ktadoj.Web/appsettings.json) |
| Вход JWT | [`src/Ktadoj.Web/Ktadoj.Web/Components/Pages/LoginJwt.razor`](src/Ktadoj.Web/Ktadoj.Web/Components/Pages/LoginJwt.razor) |
| Передача токена в hub | `Program.cs` → `JwtBearerEvents.OnMessageReceived` + [`Chat.razor`](src/Ktadoj.Web/Ktadoj.Web.Client/Pages/Chat.razor) → `AccessTokenProvider` |

**Проверка:**
1. Выйти (`/logout`)  
2. `/login-jwt` — получить токен (сохраняется в `localStorage`)  
3. `/chat` — чат с авторизацией по токену  

**Скриншот:** страница JWT-входа с фрагментом токена и работающий чат.

---

## 6. Навигация

[`src/Ktadoj.Web/Ktadoj.Web/Components/Layout/NavMenu.razor`](src/Ktadoj.Web/Ktadoj.Web/Components/Layout/NavMenu.razor)

---

## Команды

```bash
# Сборка
dotnet build Ktadoj.slnx

# Запуск
cd src/Ktadoj.Web/Ktadoj.Web && dotnet run
```
