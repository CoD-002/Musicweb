function Append-Stage3($doc, $assets) {
    Add-Heading $doc 1 "ЭТАП 3: РЕАЛИЗАЦИЯ СИСТЕМЫ"

    Add-Heading $doc 2 "3.1. Создание и настройка проекта"
    Add-Para $doc "Решение состоит из трёх проектов: серверного ASP.NET Core 8 Web API (MusicStream.Api), проекта модульных тестов (MusicStream.Tests) и клиентского SPA-приложения на React со сборщиком Vite (MusicStream.Client). Инициализация проектов выполняется следующими командами:"
    Add-CodeBlock $doc @"
dotnet new sln -n MusicStream
dotnet new webapi -n MusicStream.Api --use-controllers
dotnet new xunit -n MusicStream.Tests
dotnet sln add MusicStream.Api/MusicStream.Api.csproj MusicStream.Tests/MusicStream.Tests.csproj
npm create vite@latest MusicStream.Client -- --template react
"@

    Add-Para $doc "Структура каталогов серверной, тестовой и клиентской частей представлена на рисунке 3.1. Каждый каталог отвечает за собственный слой приложения (NFR-7)."
    Add-ImageWithCaption $doc "$assets\diagram_project_structure.png" "Рисунок 3.1 — Структура папок решения MusicStream" 470

    Add-Para $doc "Для работы с PostgreSQL через ADO.NET, документирования API в Swagger, защиты учётных записей, интеграции с Jamendo API, логирования и построения клиентского интерфейса подключены библиотеки, перечисленные в таблице 3.1."
    Add-TableCaption $doc "Таблица 3.1 — Подключённые библиотеки серверного и клиентского проектов"
    Add-StyledTable $doc @("Пакет / библиотека", "Проект", "Назначение в системе") @(
        @("Npgsql", "MusicStream.Api", "Официальный ADO.NET-провайдер для работы с PostgreSQL и пула соединений"),
        @("Swashbuckle.AspNetCore", "MusicStream.Api", "Генерация спецификации OpenAPI и интерактивного интерфейса Swagger UI"),
        @("BCrypt.Net-Next", "MusicStream.Api", "Криптостойкое хеширование и проверка паролей пользователей (NFR-3)"),
        @("Microsoft.AspNetCore.Authentication.JwtBearer", "MusicStream.Api", "Проверка JWT-токенов и извлечение ролей при авторизации (NFR-4)"),
        @("Microsoft.Extensions.Http.Polly", "MusicStream.Api", "Политики повторных попыток и таймаута при запросах к Jamendo API (NFR-6)"),
        @("Serilog.AspNetCore", "MusicStream.Api", "Структурированное логирование событий в консоль и файлы (NFR-8)"),
        @("xunit, Moq, Microsoft.NET.Test.Sdk", "MusicStream.Tests", "Запуск модульных тестов и создание mock-объектов репозиториев и HttpClient"),
        @("react, react-dom, react-router-dom", "MusicStream.Client", "Компонентный SPA-интерфейс и маршрутизация без перезагрузки страниц"),
        @("vite, @vitejs/plugin-react", "MusicStream.Client", "Быстрая сборка фронтенда, HMR-сервер разработки и проксирование /api")
    ) @(175, 105, 200)

    Add-Para $doc "В файле Program.cs настраиваются пул подключений NpgsqlDataSource, регистрация ADO.NET-репозиториев, клиент Jamendo с политикой Polly, CORS для взаимодействия с Vite-сервером (http://localhost:5173) и Swagger с поддержкой авторизации по Bearer-токену (FR-15, NFR-6). Ниже приведён основной фрагмент конфигурации подключений и внешних библиотек:"
    Add-CodeBlock $doc @"
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITrackRepository, TrackRepository>();
builder.Services.AddScoped<IPlaylistRepository, PlaylistRepository>();
builder.Services.AddScoped<IInteractionRepository, InteractionRepository>();

builder.Services.AddMemoryCache(opt => opt.SizeLimit = 1000);
builder.Services.AddHttpClient<IJamendoService, JamendoService>(client =>
{
    client.BaseAddress = new Uri("https://api.jamendo.com/v3.0/");
    client.Timeout = TimeSpan.FromSeconds(5);
})
.AddTransientHttpErrorPolicy(p => p.WaitAndRetryAsync(3, _ => TimeSpan.FromSeconds(1)));

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MusicStream API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
});
"@

    Add-Para $doc "На клиентской стороне в файле vite.config.js настроено проксирование маршрутов /api на адрес серверного приложения (http://localhost:5000), что упрощает отправку AJAX-запросов в режиме разработки. Секретные ключи (Jamendo:ClientId и Jwt:Key) не хранятся в открытом репозитории и задаются через user-secrets или переменные окружения."

    Add-Heading $doc 2 "3.2. Реализация моделей и базы данных"
    Add-Para $doc "Доменная модель серверной части состоит из шести сущностей: User (учётная запись слушателя или администратора с хешем пароля, ролью и флагом блокировки IsBlocked), Track (локальный кэш метаданных композиции из Jamendo без хранения аудиофайла), Playlist (пользовательский плейлист), PlaylistTrack (связующая таблица с порядковым номером Position), Like (отметка «нравится» для рекомендаций) и ListenHistory (запись истории прослушивания с флагом полного воспроизведения IsFullPlay). Ниже приведён код основных моделей:"
    Add-CodeBlock $doc @"
public class User
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string UserName { get; set; } = null!;
    [Required, MaxLength(256)] public string Email { get; set; } = null!;
    [Required] public string PasswordHash { get; set; } = null!;
    [Required, MaxLength(20)] public string Role { get; set; } = "User";
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Track
{
    public int Id { get; set; }
    [Required, MaxLength(50)] public string JamendoId { get; set; } = null!;
    [Required, MaxLength(300)] public string Title { get; set; } = null!;
    [MaxLength(300)] public string Artist { get; set; } = string.Empty;
    [MaxLength(100)] public string Genre { get; set; } = "Unknown";
    [MaxLength(500)] public string AudioUrl { get; set; } = string.Empty;
    [MaxLength(500)] public string CoverUrl { get; set; } = string.Empty;
    public int Duration { get; set; }
}
"@

    Add-Para $doc "Подключение к PostgreSQL организовано через класс DbConnectionFactory, который открывает NpgsqlConnection из общего пула NpgsqlDataSource (NFR-5). При запуске API класс DbInitializer считывает файл Data/schema.sql и выполняет DDL-инструкции через NpgsqlCommand. В схеме SQL определены ограничения целостности: уникальность email и user_name в users, уникальность jamendo_id в tracks, составное ограничение UNIQUE (user_id, name) в playlists, UNIQUE (user_id, track_id) в likes и составной первичный ключ PRIMARY KEY (playlist_id, track_id) в playlist_tracks. Набор таблиц и связей полностью соответствует ER-диаграмме и диаграмме классов этапа 2."
    Add-Para $doc "Все операции с базой данных выполняются параметризованными SQL-запросами ADO.NET. Ниже показан пример добавления трека в плейлист с использованием транзакции NpgsqlTransaction в PlaylistRepository:"
    Add-CodeBlock $doc @"
public async Task AddTrackAsync(int playlistId, int trackId)
{
    const string posSql = "SELECT COALESCE(MAX(position), 0) + 1 FROM playlist_tracks WHERE playlist_id = @playlistId;";
    const string insertSql = "INSERT INTO playlist_tracks (playlist_id, track_id, position) VALUES (@playlistId, @trackId, @position);";

    await using var conn = await _factory.CreateConnectionAsync();
    await using var tx = await conn.BeginTransactionAsync();

    int nextPos;
    await using (var posCmd = new NpgsqlCommand(posSql, conn, tx))
    {
        posCmd.Parameters.AddWithValue("playlistId", playlistId);
        nextPos = Convert.ToInt32(await posCmd.ExecuteScalarAsync());
    }

    await using (var insertCmd = new NpgsqlCommand(insertSql, conn, tx))
    {
        insertCmd.Parameters.AddWithValue("playlistId", playlistId);
        insertCmd.Parameters.AddWithValue("trackId", trackId);
        insertCmd.Parameters.AddWithValue("position", nextPos);
        await insertCmd.ExecuteNonQueryAsync();
    }

    await tx.CommitAsync();
}
"@

    Add-Heading $doc 2 "3.3. Валидация и обработка ошибок"
    Add-Para $doc "Валидация данных реализована на двух уровнях: на сервере с помощью атрибутов DataAnnotations и проверки ModelState, и на клиенте в формах React (NFR-11). Клиентская проверка предупреждает пользователя до отправки AJAX-запроса (например, при пустом названии плейлиста или коротком поисковом запросе), а серверная проверка гарантирует целостность данных даже при прямом вызове API через Swagger."
    Add-CodeBlock $doc @"
public class PlaylistCreateDto
{
    [Required(ErrorMessage = "Название обязательно")]
    [MaxLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
    public string Name { get; set; } = null!;

    [MaxLength(1000)]
    public string? Description { get; set; }
}
"@
    Add-Para $doc "В контроллерах при нарушении ограничений модели возвращается HTTP 400 BadRequest(ModelState), а при обращении к несуществующей или чужой записи — HTTP 404 NotFound с пояснением. Например, при запросе плейлиста проверяется одновременное совпадение идентификатора плейлиста и текущего пользователя:"
    Add-CodeBlock $doc @"
var detail = await _playlistRepo.GetDetailAsync(id, User.GetUserId());
if (detail is null)
    return NotFound(new { message = "Плейлист не найден" });
"@
    Add-Para $doc "Нарушения предметных правил (повторный лайк одного трека, дублирующееся название плейлиста у одного пользователя, повторное добавление трека в плейлист) перехватываются до записи в PostgreSQL и возвращают HTTP 409 Conflict. Непредвиденные исключения и сбои Jamendo API централизованно обрабатываются в GlobalExceptionMiddleware: при ExternalApiException клиент получает HTTP 503 Service Unavailable (NFR-6), а при прочих сбоях — HTTP 500. Сводка кодов ответов приведена в таблице 3.2."
    Add-TableCaption $doc "Таблица 3.2 — Стандартные коды ответов API при ошибках"
    Add-StyledTable $doc @("Ситуация", "HTTP-код", "Сообщение пользователю") @(
        @("Некорректные или пустые поля входного DTO", "400 Bad Request", "Список ошибок валидации по полям"),
        @("Отсутствует или недействителен JWT-токен", "401 Unauthorized", "Неверный email или пароль / требуется вход"),
        @("Недостаточно прав роли или аккаунт заблокирован", "403 Forbidden", "Доступ запрещён / Аккаунт заблокирован"),
        @("Запрашиваемый трек или плейлист не найден", "404 Not Found", "Плейлист не найден / Трек не найден"),
        @("Нарушение уникальности (лайк, имя плейлиста, трек в плейлисте)", "409 Conflict", "Плейлист с таким названием уже существует"),
        @("Сбой или таймаут внешнего каталога Jamendo API", "503 Service Unavailable", "Внешний каталог временно недоступен")
    ) @(205, 110, 165)

    Add-Para $doc "В React-компонентах (например, в PlaylistsPage.jsx) ошибки валидации выводятся в виде предупреждения над формой, а серверные ошибки из ajaxRequest отображаются в красном информационном блоке, позволяя пользователю сразу исправить ввод:"
    Add-CodeBlock $doc @"
if (!name.trim()) {
  setValidationError('Название обязательно');
  return;
}
try {
  await ajax.post('/api/playlists', { name: name.trim(), description: description.trim() || null });
  setName('');
  await loadPlaylists();
} catch (err) {
  setError(err.message);
}
"@
    Add-ScreenshotPlaceholder $doc "[Скриншот 3.1 — Проверка валидации и ошибок]" "Вставить скриншоты: (а) предупреждение «Название обязательно» в React-форме; (б) ответ 404/409 в Swagger UI или баннер ошибки в интерфейсе после запуска проекта."

    Add-Heading $doc 2 "3.4. Реализация основных функций"
    Add-Para $doc "Основные функции предметной области реализованы в REST-контроллерах и сервисах серверного API. Перечень ключевых маршрутов системы представлен в таблице 3.3."
    Add-TableCaption $doc "Таблица 3.3 — Основные endpoints REST API"
    Add-StyledTable $doc @("HTTP-метод и маршрут", "Назначение", "Результат") @(
        @("POST /api/auth/register, /login, /logout", "Регистрация, вход и выход из системы", "201/200 с JWT-токеном и профилем"),
        @("GET /api/tracks/search?q=&genre=&artist=", "Поиск треков в Jamendo с кэшированием и фильтрами", "200 со списком TrackDto"),
        @("POST / DELETE /api/tracks/{id}/like", "Постановка и снятие лайка на треке", "200 или 409 при повторном лайке"),
        @("GET /api/tracks/recommendations", "Подбор рекомендаций по жанрам лайков", "200 со списком до 20 треков"),
        @("GET, POST, PUT, DELETE /api/playlists", "Создание, чтение, переименование и удаление плейлистов", "200/201 или 409 при дубликате имени"),
        @("POST, DELETE /api/playlists/{id}/tracks", "Добавление и удаление треков в плейлисте", "200 или 404/409 при ошибке"),
        @("GET, POST /api/history", "Фиксация запуска/дослушивания и чтение истории", "200 со списком ListenHistoryDto"),
        @("GET /api/admin/users, /stats; PUT .../block", "Управление пользователями и статистика API (Admin)", "200 или 403 при отсутствии роли")
    ) @(185, 165, 130)

    Add-Para $doc "Ключевым звеном интеграции с внешним каталогом является метод JamendoService.SearchAsync. Он проверяет кэш IMemoryCache по нормализованному ключу (запрос, жанр, исполнитель), при отсутствии записи обращается к Jamendo API с параметрами namesearch, tags и artist_name, сохраняет метаданные найденных треков в PostgreSQL через UpsertRangeAsync и помещает результат в кэш на 10 минут (FR-3, FR-4, FR-14):"
    Add-CodeBlock $doc @"
public async Task<List<Track>> SearchAsync(string query, string? genre = null, string? artist = null)
{
    var cacheKey = $"jamendo:{query.Trim().ToLowerInvariant()}:{genre?.Trim().ToLowerInvariant()}:{artist?.Trim().ToLowerInvariant()}";
    if (_cache.TryGetValue(cacheKey, out List<Track>? cached) && cached is not null)
    {
        Interlocked.Increment(ref _cacheHits);
        return cached;
    }

    var url = $"tracks/?client_id={Uri.EscapeDataString(_clientId)}&format=json&limit=30&include=musicinfo&namesearch={Uri.EscapeDataString(query.Trim())}";
    if (!string.IsNullOrWhiteSpace(genre)) url += $"&tags={Uri.EscapeDataString(genre.Trim())}";
    if (!string.IsNullOrWhiteSpace(artist)) url += $"&artist_name={Uri.EscapeDataString(artist.Trim())}";

    var response = await _http.GetFromJsonAsync<JamendoResponse>(url);
    var mapped = response?.Results.Select(MapToTrack).ToList() ?? new List<Track>();
    var saved = mapped.Count > 0 ? await _trackRepo.UpsertRangeAsync(mapped) : mapped;

    _cache.Set(cacheKey, saved, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10), Size = 1 });
    return saved;
}
"@

    Add-Para $doc "Управление плейлистами выполняется в PlaylistsController: перед созданием проверяется уникальность названия (ExistsByNameAsync), а перед добавлением трека проверяется существование обоих объектов и отсутствие дубликата (FR-7, FR-8). Рекомендации в RecommendationService выбирают жанры лайкнутых треков пользователя и возвращают до 20 популярных треков этих жанров, исключая уже лайкнутые (FR-11)."
    Add-Para $doc "На клиентской стороне взаимодействие React с ASP.NET Core Web API реализовано через единый модуль src/api/ajaxClient.js. Он формирует асинхронные AJAX-запросы через Fetch API, автоматически подставляет заголовок Authorization: Bearer <token> из localStorage, добавляет заголовок X-Requested-With и преобразует HTTP-ошибки 400–503 в понятные исключения ApiError:"
    Add-CodeBlock $doc @"
export async function ajaxRequest(endpoint, options = {}) {
  const token = localStorage.getItem('ms_token');
  const headers = {
    'Content-Type': 'application/json',
    'X-Requested-With': 'XMLHttpRequest',
    ...(options.headers || {})
  };
  if (token) headers.Authorization = `Bearer ${token}`;

  const response = await fetch(`${API_BASE}${endpoint}`, { ...options, headers });
  const text = await response.text();
  const data = text ? JSON.parse(text) : null;
  if (!response.ok) throw new ApiError(response.status, data?.message || data?.error || 'Ошибка запроса');
  return data;
}
"@

    Add-Para $doc "На странице поиска (SearchPage.jsx) отображаются состояния загрузки, пустого результата и ошибки внешнего API, а в компоненте AudioPlayer.jsx воспроизведение через HTML5 <audio> автоматически фиксирует старт и полное дослушивание трека (событие ended) через AJAX-запрос POST /api/history (FR-5, FR-10, NFR-9):"
    Add-CodeBlock $doc @"
useEffect(() => {
  if (!currentTrack || !audioRef.current) return;
  audioRef.current.src = currentTrack.audioUrl;
  audioRef.current.play().catch(() => {});
  ajax.post('/api/history', { trackId: currentTrack.id, isFullPlay: false }).catch(() => {});
}, [currentTrack]);

const handleEnded = () => {
  if (!currentTrack) return;
  ajax.post('/api/history', { trackId: currentTrack.id, isFullPlay: true }).catch(() => {});
};
"@

    Add-Para $doc "Сопоставление реализованного интерфейса с прототипами раздела 2.4 подтверждает полное соответствие: верхняя шапка навигации, панель поиска с фильтрами жанра и исполнителя, адаптивная 3/2-колоночная сетка карточек (NFR-2), экран списка плейлистов с переходом на /playlists/:id и закреплённый внизу плеер реализованы в точном соответствии с макетами. Единственное дополнение относительно базовых прототипов — добавление информационных баннеров статуса загрузки и ошибок AJAX для выполнения NFR-11."
    Add-ScreenshotPlaceholder $doc "[Скриншот 3.2 — Работа основных функций в Swagger UI и React]" "Вставить скриншоты: (а) страница поиска с результатами из Jamendo и активным нижним плеером; (б) страница плейлиста со списком треков; (в) интерфейс Swagger UI со списком endpoints."

    Add-Heading $doc 2 "3.5. Аутентификация и разграничение доступа"
    Add-Para $doc "На серверной стороне разграничение доступа строится на двух ролях: User и Admin. Роль User автоматически присваивается при регистрации в методе AuthController.Register, а учётная запись администратора (admin@musicstream.local) создаётся при первичной инициализации базы данных в DbInitializer. Пароли хешируются с помощью BCrypt.Net.BCrypt.HashPassword (NFR-3)."
    Add-Para $doc "При успешном входе AuthService.GenerateJwtToken формирует подписанный JWT-токен, содержащий идентификатор пользователя, имя, email и роль (ClaimTypes.Role). Все защищённые контроллеры помечены атрибутом [Authorize], а контроллер администрирования — [Authorize(Roles = ""Admin"")]. Дополнительно BlockedUserMiddleware проверяет флаг is_blocked в PostgreSQL и блокирует доступ заблокированному пользователю с кодом 403 (NFR-4). Ниже приведены методы регистрации и входа из AuthController:"
    Add-CodeBlock $doc @"
[HttpPost("login")]
public async Task<IActionResult> Login([FromBody] LoginDto dto)
{
    if (!ModelState.IsValid) return BadRequest(ModelState);
    var user = await _userRepo.GetByEmailAsync(dto.Email.Trim());
    if (user is null || !_authService.VerifyPassword(dto.Password, user.PasswordHash))
        return Unauthorized(new { message = "Неверный email или пароль" });
    if (user.IsBlocked)
        return StatusCode(StatusCodes.Status403Forbidden, new { message = "Учётная запись заблокирована администратором" });

    var token = _authService.GenerateJwtToken(user);
    return Ok(new AuthResponseDto { Token = token, User = ToProfile(user) });
}
"@

    Add-Para $doc "Принадлежность плейлистов, лайков и истории конкретному пользователю обеспечивается на уровне SQL-запросов: во всех выборках и изменениях в репозиториях присутствует условие WHERE user_id = @userId, где userId извлекается строго из проверенного JWT-токена на сервере."
    Add-Para $doc "В клиентском приложении состояние авторизованного пользователя хранится в AuthContext.jsx (профиль, токен, методы login, register и logout, очищающий сессию). Компонент ProtectedRoute.jsx перенаправляет неавторизованных пользователей на страницу /login и скрывает административные разделы от обычных слушателей. При этом сокрытие кнопок и маршрутов в React носит исключительно интерфейсный характер и не заменяет обязательную проверку JWT-токена, роли Admin и владельца записи на стороне ASP.NET Core Web API."
    Add-ScreenshotPlaceholder $doc "[Скриншот 3.3 — Аутентификация и проверка прав доступа]" "Вставить скриншоты: (а) экран входа/регистрации в React; (б) сообщение 403 Forbidden при попытке доступа к /admin без роли администратора."
}
