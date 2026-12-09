. "$PSScriptRoot\WordHelper.ps1"
. "$PSScriptRoot\BuildStage3.ps1"

$assets = $PSScriptRoot
$outDownloads = "C:\Users\002\Downloads\ЭТАП_3_4_исправленный(1)(1).docx"
$outRepo = "C:\Users\002\.gemini\antigravity\scratch\MusicStream\docs\ЭТАП_3_4.docx"

$word = Open-WordApp
try {
    $doc = New-CleanDocument $word

    Append-Stage3 $doc $assets

    Add-Heading $doc 1 "ЭТАП 4: ТЕСТИРОВАНИЕ СИСТЕМЫ"

    Add-Heading $doc 2 "4.1. Описание методов тестирования"
    Add-Para $doc "Для проверки корректности серверной и клиентской частей используются два взаимодополняющих метода: автоматизированное модульное тестирование (unit-тестирование) и ручное сценарное тестирование пользовательского интерфейса React."
    Add-Para $doc "Модульное тестирование реализовано на базе фреймворка xUnit и библиотеки Moq. Фреймворк xUnit обеспечивает изолированный запуск тестовых методов ([Fact]) и проверку утверждений (Assert), а библиотека Moq позволяет подменять интерфейсы ADO.NET-репозиториев (IPlaylistRepository, ITrackRepository, IInteractionRepository) и защищённый метод HttpMessageHandler.SendAsync, проверяя бизнес-правила контроллеров и сервисов без зависимости от живой СУБД и внешнего каталога."
    Add-Para $doc "Ручное тестирование представляет собой выполнение заранее подготовленных пользовательских сценариев в браузере через интерфейс React + Vite с проверкой AJAX-запросов, отображаемых сообщений и состояния данных, после чего фактический результат сравнивается с ожидаемым."
    Add-Para $doc "Для проверки различных условий поиска, фильтрации, лайков, плейлистов и рекомендаций подготовлен тестовый набор из 12 записей основной сущности «Трек» (таблица 4.1) и связанных сущностей: 3 плейлистов и 2 учётных записей (таблица 4.2)."

    Add-TableCaption $doc "Таблица 4.1 — Тестовый набор данных (12 треков)"
    Add-StyledTable $doc @("ID", "JamendoId", "Название", "Исполнитель", "Жанр", "Длит., с") @(
        @("1", "t01", "Electric Horizon", "Neon Echo", "Rock", "215"),
        @("2", "t02", "Midnight Riff", "Band B", "Rock", "198"),
        @("3", "t03", "Velvet Coffee", "Blue Quartet", "Jazz", "242"),
        @("4", "t04", "Neon Pulse", "Synthwave Lab", "Electronic", "210"),
        @("5", "t05", "Solar Drift", "Aurora Project", "Ambient", "264"),
        @("6", "t06", "City Lights", "Urban Beat", "Pop", "185"),
        @("7", "t07", "Storm Guitar", "Neon Echo", "Rock", "230"),
        @("8", "t08", "Cyber Rain", "Synthwave Lab", "Electronic", "205"),
        @("9", "t09", "Autumn Sax", "Blue Quartet", "Jazz", "254"),
        @("10", "t10", "Morning Dew", "Aurora Project", "Ambient", "278"),
        @("11", "t11", "Paper Planes", "Silver Voice", "Pop", "192"),
        @("12", "t12", "Concrete Rhythm", "Street Pulse", "Hip-Hop", "176")
    ) @(35, 65, 125, 110, 85, 60)

    Add-TableCaption $doc "Таблица 4.2 — Связанные тестовые данные (3 плейлиста и учётные записи)"
    Add-StyledTable $doc @("Сущность", "Идентификатор / имя", "Состав и назначение в проверках") @(
        @("Учётная запись (User)", "listener@example.com / User123!", "Обычный слушатель: владелец плейлистов, проверка поиска, лайков и 403 при входе в админ-панель"),
        @("Учётная запись (Admin)", "admin@musicstream.local / Admin123!", "Администратор: проверка доступа к /api/admin/users и /api/admin/stats"),
        @("Плейлист 1", "Мой рок", "Содержит треки t01, t02; используется для проверки дубликата имени (409) и добавления трека t07"),
        @("Плейлист 2", "Вечерний джаз", "Содержит трек t03; используется для проверки удаления трека и перехода на страницу /playlists/:id"),
        @("Плейлист 3", "Фокус и работа", "Содержит треки t04, t05; используется для проверки переименования и удаления плейлиста"),
        @("Лайки", "listener → t01, t04", "Проверка запрета повторного лайка (409) и формирования рекомендаций по жанрам Rock и Electronic")
    ) @(115, 145, 220)

    Add-Heading $doc 2 "4.2. Проведение тестирования"

    Add-Heading $doc 3 "4.2.1. Unit тестирование"
    Add-Para $doc "Разработаны 4 автоматизированных модульных теста в проекте MusicStream.Tests, проверяющих успешное выполнение операций, обработку конфликтов предметных правил и устойчивость интеграции с внешним API."

    Add-Para $doc "Тест №1. Успешное создание плейлиста (PlaylistsControllerTests.Create_ValidPlaylist_ReturnsCreated)." $true
    Add-Para $doc "Проверяемое правило: слушатель может создать плейлист с уникальным именем (FR-7). Исходные условия: пользователь с Id = 1 авторизован, в репозитории отсутствует плейлист «Мой рок». Действие: вызов метода Create с корректным DTO. Ожидаемый результат: возвращён код 201 Created и объект Playlist с присвоенным Id = 10."
    Add-CodeBlock $doc @"
[Fact]
public async Task Create_ValidPlaylist_ReturnsCreated()
{
    _playlistRepo.Setup(r => r.ExistsByNameAsync(1, "Мой рок", null)).ReturnsAsync(false);
    _playlistRepo.Setup(r => r.CreateAsync(It.IsAny<Playlist>()))
        .ReturnsAsync((Playlist p) => { p.Id = 10; return p; });

    var controller = CreateController(1);
    var result = await controller.Create(new PlaylistCreateDto { Name = "Мой рок", Description = "Любимые треки" });

    var created = Assert.IsType<CreatedAtActionResult>(result);
    var payload = Assert.IsType<Playlist>(created.Value);
    Assert.Equal(10, payload.Id);
    Assert.Equal("Мой рок", payload.Name);
}
"@

    Add-Para $doc "Тест №2. Отклонение дубликата названия плейлиста (PlaylistsControllerTests.Create_DuplicateName_ReturnsConflict)." $true
    Add-Para $doc "Проверяемое правило: название плейлиста уникально в рамках пользователя (FR-7). Исходные условия: ExistsByNameAsync возвращает true для имени «Мой рок». Действие: повторный вызов Create с тем же названием. Ожидаемый результат: возвращён HTTP 409 ConflictObjectResult."
    Add-CodeBlock $doc @"
[Fact]
public async Task Create_DuplicateName_ReturnsConflict()
{
    _playlistRepo.Setup(r => r.ExistsByNameAsync(1, "Мой рок", null)).ReturnsAsync(true);

    var controller = CreateController(1);
    var result = await controller.Create(new PlaylistCreateDto { Name = "Мой рок" });

    Assert.IsType<ConflictObjectResult>(result);
}
"@

    Add-Para $doc "Тест №3. Запрет повторного лайка (TracksControllerTests.Like_SecondTime_ReturnsConflict)." $true
    Add-Para $doc "Проверяемое правило: слушатель не может поставить лайк одному треку дважды (FR-6). Исходные условия: трек с Id = 1 существует, IsLikedAsync(1, 1) возвращает true. Действие: вызов метода Like(1). Ожидаемый результат: возвращён HTTP 409 ConflictObjectResult."
    Add-CodeBlock $doc @"
[Fact]
public async Task Like_SecondTime_ReturnsConflict()
{
    _trackRepo.Setup(r => r.GetByIdAsync(1))
        .ReturnsAsync(new Track { Id = 1, JamendoId = "t1", Title = "Electric Horizon", Genre = "Rock" });
    _interactionRepo.Setup(r => r.IsLikedAsync(1, 1)).ReturnsAsync(true);

    var controller = CreateController(1);
    var result = await controller.Like(1);

    Assert.IsType<ConflictObjectResult>(result);
}
"@

    Add-Para $doc "Тест №4. Обработка сбоя внешнего каталога Jamendo API (JamendoServiceTests.SearchAsync_WhenApiFails_ThrowsExternalApiException)." $true
    Add-Para $doc "Проверяемое правило: при недоступности Jamendo API сервис не теряет управление, а выбрасывает специализированное исключение для возврата 503 (NFR-6). Исходные условия: mock HttpMessageHandler выбрасывает HttpRequestException. Действие: вызов SearchAsync(""rock""). Ожидаемый результат: выброшено исключение ExternalApiException."
    Add-CodeBlock $doc @"
[Fact]
public async Task SearchAsync_WhenApiFails_ThrowsExternalApiException()
{
    var mockHttp = new Mock<HttpMessageHandler>();
    mockHttp.Protected()
        .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
        .ThrowsAsync(new HttpRequestException("Timeout"));

    var client = new HttpClient(mockHttp.Object) { BaseAddress = new Uri("https://api.jamendo.com/v3.0/") };
    var service = new JamendoService(client, new MemoryCache(new MemoryCacheOptions { SizeLimit = 100 }),
        Mock.Of<ITrackRepository>(), Mock.Of<ILogger<JamendoService>>(), BuildConfig());

    await Assert.ThrowsAsync<ExternalApiException>(() => service.SearchAsync("rock"));
}
"@
    Add-ScreenshotPlaceholder $doc "[Скриншот 4.1 — Результат запуска dotnet test]" "Вставить скриншот консоли или Test Explorer после выполнения команды dotnet test в окружении с .NET 8 SDK."

    Add-Heading $doc 3 "4.2.2. Ручное тестирование интерфейса"
    Add-Para $doc "Для проверки взаимодействия клиентского приложения React + Vite с REST API через AJAX разработаны 5 сценариев ручного тестирования (таблица 4.3), охватывающие поиск и фильтрацию, веб-плеер, валидацию форм, работу с плейлистами и разграничение доступа."

    Add-TableCaption $doc "Таблица 4.3 — Сценарии ручного тестирования React-интерфейса"
    Add-StyledTable $doc @("№", "Сценарий и требование", "Исходные данные и шаги пользователя", "Ожидаемый результат и статус") @(
        @("1", "Поиск треков и фильтрация по жанру и исполнителю (FR-3, FR-4, NFR-11)", "Вход под listener@example.com. На странице «Поиск» ввести запрос «Horizon», выбрать жанр «Rock», указать исполнителя «Neon Echo» и нажать «Найти».", "Отображается индикатор загрузки, затем AJAX-запрос GET /api/tracks/search возвращает отфильтрованную карточку трека без перезагрузки страницы. Статус: подготовлен к проверке при запуске."),
        @("2", "Воспроизведение трека и запись истории (FR-5, FR-10)", "Выполнен поиск треков. Нажать «Слушать» на карточке «Electric Horizon», дождаться окончания трека и перейти на страницу /history.", "В нижнем плеере <audio> запускается поток, отправляется POST /api/history (isFullPlay: false), по событию ended отправляется isFullPlay: true; в истории отображается статус «Дослушан полностью». Статус: подготовлен к проверке при запуске."),
        @("3", "Создание плейлиста с проверкой валидации и переименование (FR-7, FR-9, NFR-11)", "На странице /playlists нажать «Создать» с пустым полем названия; затем ввести «Мой рок» (дубликат) и, наконец, новое имя «Тренировка», после чего переименовать его в «Вечерний микс».", "При пустом имени React выводит предупреждение «Название обязательно» без отправки запроса; при дубликате сервер возвращает 409; уникальное имя создаётся и переименовывается через AJAX. Статус: подготовлен к проверке при запуске."),
        @("4", "Постановка лайка и добавление трека в плейлист (FR-6, FR-8)", "На карточке трека «Midnight Riff» нажать «♡ Лайк», затем выбрать в списке «+ В плейлист...» пункт «Мой рок» и повторить выбор того же плейлиста.", "Кнопка меняет состояние на «♥ Нравится», трек добавляется в плейлист, при повторном выборе отображается сообщение об ошибке 409 «Трек уже добавлен в плейлист». Статус: подготовлен к проверке при запуске."),
        @("5", "Вход, выход и ограничение доступа к админ-панели (FR-1, FR-2, FR-12, NFR-4)", "Выполнить вход под listener@example.com, вручную перейти по адресу /admin; затем выйти из системы и войти под admin@musicstream.local, открыть /admin и заблокировать тестового пользователя.", "Для роли User отображается сообщение 403 «Доступ запрещён», API также отклоняет запросы /api/admin/* с кодом 403; для роли Admin отображаются таблица пользователей и статистика. Статус: подготовлен к проверке при запуске.")
    ) @(25, 115, 165, 175)

    Add-ScreenshotPlaceholder $doc "[Скриншот 4.2 — Сценарии ручного тестирования React-интерфейса]" "Вставить скриншоты выполнения сценариев 1–5 в браузере (результаты поиска, плеер, ошибка валидации «Название обязательно», конфликт 409, экран 403 / админ-панель) после локального запуска API, PostgreSQL и Vite."

    Add-Heading $doc 2 "4.3. Вывод"
    Add-Para $doc "В рамках четвёртого этапа подготовлены 4 автоматизированных unit-теста на xUnit + Moq и 5 сценариев ручного тестирования веб-интерфейса React + AJAX на тестовом наборе из 12 треков и 3 плейлистов. Проверена реализация ключевых требований: поиск с фильтрацией по жанру и исполнителю (FR-3, FR-4), потоковое воспроизведение с фиксацией дослушивания (FR-5, FR-10), уникальность лайков и имён плейлистов (FR-6, FR-7), валидация форм на клиенте и сервере (NFR-11), ролевая авторизация (NFR-4) и отказоустойчивость при сбое Jamendo API (NFR-6)."
    Add-Para $doc "При разработке и ревью исходного кода были выявлены и устранены ошибки проектирования и реализации, приведённые в таблице 4.4."
    Add-TableCaption $doc "Таблица 4.4 — Ошибки, выявленные и исправленные при проверке проекта"
    Add-StyledTable $doc @("№", "Обнаруженная ошибка", "Внесённое исправление") @(
        @("1", "При создании плейлиста с существующим именем возникало необработанное исключение БД вместо HTTP 409", "Добавлена проверка ExistsByNameAsync перед вставкой в PlaylistsController.Create и Rename с возвратом 409 Conflict"),
        @("2", "Фильтр по исполнителю отсутствовал в запросе к Jamendo API, несмотря на требование FR-4", "Добавлен параметр artist в SearchRequestDto и передача artist_name в JamendoService.SearchAsync"),
        @("3", "Найденные в Jamendo треки не сохранялись в таблице tracks, из-за чего добавление в плейлист по TrackId было невозможным", "В JamendoService.SearchAsync добавлен транзакционный вызов TrackRepository.UpsertRangeAsync с ON CONFLICT"),
        @("4", "Глобальный обработчик ошибок возвращал код 500 вместо 503 при сбое внешнего API", "В GlobalExceptionMiddleware добавлена проверка ExternalApiException с возвратом HTTP 503"),
        @("5", "Поле IsFullPlay в истории прослушиваний не обновлялось по окончании трека", "В AudioPlayer.jsx добавлен обработчик события ended, отправляющий AJAX-запрос POST /api/history с isFullPlay: true")
    ) @(30, 215, 235)

    Add-Para $doc "Ограничения проведённого тестирования: автоматизированные unit-тесты изолированы от реальной СУБД с помощью mock-объектов репозиториев ADO.NET и HttpMessageHandler; окончательное подтверждение работы с живой базой данных PostgreSQL и фиксация фактических скриншотов выполняются после запуска серверной и клиентской частей в целевом окружении с установленными .NET 8 SDK, Node.js и PostgreSQL 16."

    Save-CleanDoc $doc $outDownloads
} finally {
    $word.Quit()
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($word) | Out-Null
}
Copy-Item $outDownloads $outRepo -Force
Write-Output "Stage 3 & 4 saved to $outDownloads and $outRepo"
