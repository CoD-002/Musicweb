# MusicStream

Веб-приложение для поиска и прослушивания музыки через внешний каталог **Jamendo API** с личными плейлистами, лайками, историей прослушиваний и рекомендациями.

## Стек технологий
- **Backend**: ASP.NET Core 8 Web API, Swagger (`Swashbuckle.AspNetCore`), ADO.NET (`Npgsql`), PostgreSQL 16, BCrypt, JWT Bearer, Polly, IMemoryCache, Serilog
- **Frontend**: React 18, Vite, React Router, AJAX (`fetch`), HTML5 `<audio>`
- **Тестирование**: xUnit, Moq

## Быстрый запуск

### 1. PostgreSQL
Создайте базу данных `musicstream` и при необходимости скорректируйте строку подключения в `MusicStream.Api/appsettings.Development.json`.
При старте API файл `Data/schema.sql` автоматически создаст таблицы и учётную запись администратора по умолчанию (`admin@musicstream.local` / `Admin123!`).

### 2. Backend (ASP.NET Core Web API + Swagger)
```bash
cd MusicStream.Api
dotnet user-secrets set "Jamendo:ClientId" "<ВАШ_JAMENDO_CLIENT_ID>"
dotnet run --urls http://localhost:5000
```
Swagger UI будет доступен по адресу: `http://localhost:5000/swagger`

### 3. Frontend (React + Vite)
```bash
cd MusicStream.Client
npm install
npm run dev
```
Клиент откроется на `http://localhost:5173` и проксирует `/api/*` на `http://localhost:5000`.

### 4. Unit-тесты
```bash
dotnet test
```
