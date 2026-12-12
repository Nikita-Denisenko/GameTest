# 🎮 GameTest Backend API

<hr>

<h2>📖 О ПРОЕКТЕ</h2>

<p>Бэкенд для игры в жанре Survivor-like. Построен на <strong>Clean Architecture</strong>, <strong>DDD</strong> и <strong>CQRS + MediatR</strong>.</p>
<p><strong>Стек:</strong> ASP.NET Core 9, Entity Framework Core 9, MySQL 8, JWT, FluentValidation</p>
<img width="1280" height="651" alt="image" src="https://github.com/user-attachments/assets/faae60ef-5373-4659-80a1-a938b6815cf6" />
<img width="1280" height="630" alt="image" src="https://github.com/user-attachments/assets/1eb0eec5-c758-4a8e-9651-124f7a6669c6" />



<hr>

<h2>📁 СТРУКТУРА ПРОЕКТА</h2>

<ul>
  <li><strong>GameTest.Domain</strong> — сущности, Value Objects, Enums, Exceptions</li>
  <li><strong>GameTest.Domain.Tests</strong> — модульные тесты доменных сущностей (xUnit)</li>
  <li><strong>GameTest.Application</strong> — CQRS, MediatR, Handlers, DTOs, Interfaces</li>
  <li><strong>GameTest.Infrastructure</strong> — DbContext, Configurations, Migrations</li>
  <li><strong>GameTest.API</strong> — Controllers, Middleware, Swagger</li>
</ul>

<hr>

<h2>📡 API ENDPOINTS</h2>

<h3>🔓 Auth (Публичные)</h3>

<h4>POST /api/auth/register</h4>

<pre>
{
  "nickname": "Vasya",
  "email": "vasya@mail.com",
  "password": "password123"
}
</pre>

<h4>POST /api/auth/login</h4>

<pre>
{
  "email": "vasya@mail.com",
  "password": "password123"
}
</pre>

<strong>Response:</strong>

<pre>
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
</pre>

<hr>

<h3>🔒 PlayerProfile (Требуется JWT)</h3>

<h4>GET /api/player-profile</h4>

<p>Получение профиля авторизованного игрока.</p>

<strong>Response:</strong>

<pre>
{
  "nickname": "Vasya",
  "email": "vasya@mail.com",
  "registeredAt": "2026-07-14T12:00:00Z",
  "gold": 1000,
  "totalKills": 0
}
</pre>

<h4>PATCH /api/player-profile/nickname</h4>

<p>Изменение игрового никнейма.</p>

<strong>Request:</strong>

<pre>
{
  "newNickname": "VasyaPro"
}
</pre>

<strong>Response:</strong> <code>204 No Content</code>

<hr>

<h3>📦 Catalog</h3>

<p>
  Каталог предоставляет Unity-клиенту все необходимые игровые данные.
  Поддерживается получение как полного каталога одним запросом,
  так и отдельных категорий данных.
</p>

<h4>GET /api/catalog</h4>

<p><strong>Возвращает полный каталог (CatalogReadModel):</strong></p>

<ul>
  <li><strong>Enemies</strong> — противники, их характеристики, типы атак и передвижения, награды и выпадающие предметы.</li>
  <li><strong>EnemyStats</strong> — характеристики противников.</li>
  <li><strong>Items</strong> — игровые предметы.</li>
  <li><strong>Units</strong> — игровые юниты.</li>
  <li><strong>UnitStats</strong> — характеристики юнитов.</li>
  <li><strong>Weapons</strong> — оружие.</li>
  <li><strong>WeaponStats</strong> — характеристики оружия.</li>
  <li><strong>Waves</strong> — информация о волнах противников.</li>
  <li><strong>PlayerLevels</strong> — уровни игрока.</li>
  <li><strong>Arenas</strong> — игровые арены и их параметры.</li>
  <li><strong>Cats</strong> — игровые коты, их характеристики, типы и стоимость.</li>
  <li><strong>CatStats</strong> — характеристики котов.</li>
</ul>

<h4>Получение отдельных категорий</h4>

<table>
  <thead>
    <tr>
      <th>Endpoint</th>
      <th>Описание</th>
    </tr>
  </thead>
  <tbody>
    <tr><td><code>GET /api/catalog/enemies</code></td><td>Противники</td></tr>
    <tr><td><code>GET /api/catalog/enemy-stats</code></td><td>Характеристики противников</td></tr>
    <tr><td><code>GET /api/catalog/items</code></td><td>Предметы</td></tr>
    <tr><td><code>GET /api/catalog/units</code></td><td>Юниты</td></tr>
    <tr><td><code>GET /api/catalog/unit-stats</code></td><td>Характеристики юнитов</td></tr>
    <tr><td><code>GET /api/catalog/weapons</code></td><td>Оружие</td></tr>
    <tr><td><code>GET /api/catalog/weapon-stats</code></td><td>Характеристики оружия</td></tr>
    <tr><td><code>GET /api/catalog/waves</code></td><td>Волны противников</td></tr>
    <tr><td><code>GET /api/catalog/player-levels</code></td><td>Уровни игрока</td></tr>
    <tr><td><code>GET /api/catalog/arenas</code></td><td>Арены</td></tr>
    <tr><td><code>GET /api/catalog/cats</code></td><td>Коты-питомцы</td></tr>
    <tr><td><code>GET /api/catalog/cat-stats</code></td><td>Характеристики котов</td></tr>
  </tbody>
</table>

<p>
  Unity-клиент может загрузить весь каталог при инициализации игры
  либо запрашивать необходимые категории отдельно.
</p>

<hr>

<h3>🎮 PlayerProgression (Требуется JWT)</h3>

<p>
  Управление игровым прогрессом авторизованного игрока.
  API позволяет получать информацию о приобретённых предметах,
  юнитах и оружии, а также развивать их за игровую валюту.
</p>

<h4>Получение предметов</h4>

<ul>
  <li><code>GET /api/player-progression/player-items?Page=1&amp;Size=20&amp;Type=Gloves</code> — список предметов игрока с пагинацией и фильтрацией по типу.</li>
  <li><code>GET /api/player-progression/player-items/{id}</code> — подробная информация о предмете, включая характеристики, уровень и параметры следующего улучшения.</li>
</ul>

<h4>Получение юнитов</h4>

<ul>
  <li><code>GET /api/player-progression/player-units?Page=1&amp;Size=20&amp;Type=...</code> — список доступных игроку юнитов с пагинацией и фильтрацией по типу.</li>
  <li><code>GET /api/player-progression/player-units/{id}</code> — подробная информация о юните, его характеристиках, пассивной способности и стартовом оружии.</li>
</ul>

<h4>Получение оружия</h4>

<ul>
  <li><code>GET /api/player-progression/player-weapons?Page=1&amp;Size=20&amp;Type=...</code> — список доступного игроку оружия с пагинацией и фильтрацией по типу.</li>
  <li><code>GET /api/player-progression/player-weapons/{id}</code> — подробная информация об оружии и его характеристиках.</li>
</ul>

<h4>⬆️ Система улучшений</h4>

<p>
  Система улучшений позволяет развивать предметы, юнитов и оружие.
  Улучшения выполняются за игровую валюту, а сервер отвечает
  за применение бизнес-правил, расчёт стоимости и изменение характеристик.
</p>

<h4>Улучшение предметов</h4>

<p><code>PATCH /api/player-progression/player-items/{id}/upgrade</code></p>

<p>Повышение уровня предмета и увеличение его эффекта.</p>

<strong>Response:</strong>

<pre>
{
  "playerItemId": 1,
  "newLevel": 2,
  "newEffectBonus": 10.0,
  "newPlayerGold": 900,
  "nextLevelPrice": 200,
  "nextLevelEffectBonus": 15.0
}
</pre>

<h4>Улучшение характеристик юнитов</h4>

<p><code>PATCH /api/player-progression/player-unit-properties/{id}/upgrade</code></p>

<p>Повышение уровня отдельной характеристики выбранного юнита.</p>

<strong>Response:</strong>

<pre>
{
  "playerUnitPropertyId": 1,
  "newLevel": 2,
  "newValue": 15.0,
  "newPlayerGold": 900,
  "nextLevelPrice": 200,
  "nextLevelValue": 20.0
}
</pre>

<h4>Улучшение характеристик оружия</h4>

<p><code>PATCH /api/player-progression/player-weapon-properties/{id}/upgrade</code></p>

<p>Повышение уровня отдельной характеристики выбранного оружия.</p>

<strong>Response:</strong>

<pre>
{
  "playerWeaponPropertyId": 1,
  "newLevel": 2,
  "newValue": 15.0,
  "newPlayerGold": 900,
  "nextLevelPrice": 200,
  "nextLevelValue": 20.0
}
</pre>

<p><strong>Результат каждой операции улучшения содержит:</strong></p>

<ul>
  <li>Идентификатор улучшенного объекта или характеристики.</li>
  <li>Новый уровень улучшения.</li>
  <li>Новое значение эффекта или характеристики.</li>
  <li>Остаток игровой валюты после улучшения.</li>
  <li>Стоимость и значение следующего уровня, если он доступен.</li>
</ul>

<p>
  Unity-клиент получает актуальное состояние улучшения непосредственно
  в ответе на запрос и может обновить интерфейс без дополнительного обращения к API.
</p>

<p>
  Все операции выполняются в контексте авторизованного игрока.
  Его идентификатор определяется сервером на основании JWT,
  поэтому передавать PlayerId в запросах не требуется.
</p>

<hr>

<h3>🏃 Runs (Требуется JWT)</h3>

<p>
  Управление игровыми забегами: подготовка игрового окружения,
  сохранение результатов и получение истории завершённых забегов.
</p>

<h4>Подготовка забега</h4>

<p><code>POST /api/runs/prepare-run</code></p>

<p>
  Формирование стартового набора игровых данных на основе выбранного
  игроком юнита, арены и питомца.
</p>

<strong>Request:</strong>

<pre>
{
  "playerUnitId": 1,
  "arenaId": 1,
  "catId": 1
}
</pre>

<strong>Response (RunPreparationReadModel):</strong>

<ul>
  <li><strong>ArenaId</strong> — идентификатор выбранной арены.</li>
  <li><strong>PlayerId</strong> — идентификатор игрока.</li>
  <li><strong>Unit</strong> — выбранный юнит и его данные.</li>
  <li><strong>Weapons</strong> — оружие и его характеристики.</li>
  <li><strong>Items</strong> — предметы и их характеристики.</li>
  <li><strong>Cat</strong> — выбранный питомец и его данные (может отсутствовать).</li>
</ul>

<p>
  Эндпоинт возвращает единый набор данных, необходимый Unity-клиенту
  для инициализации игрового забега, без необходимости самостоятельно
  собирать стартовое состояние из множества запросов.
</p>

<h4>Сохранение результата забега</h4>

<p><code>POST /api/runs</code></p>

<p>Сохранение результатов завершённого игрового забега.</p>

<strong>Request:</strong>

<pre>
{
  "idempotencyKey": "550e8400-e29b-41d4-a716-446655440000",
  "unitId": 1,
  "startedAt": "2026-07-14T12:00:00Z",
  "durationSeconds": 300,
  "kills": 150,
  "goldEarned": 500,
  "levelReached": 10
}
</pre>

<strong>Response (201 Created):</strong>

<pre>
{
  "runId": 1,
  "unitId": 1,
  "unitName": "Warrior",
  "startedAt": "2026-07-14T12:00:00Z",
  "durationSeconds": 300,
  "kills": 150,
  "goldEarned": 500,
  "levelReached": 10
}
</pre>

<p>
  Для защиты от повторного сохранения одного и того же забега
  используется IdempotencyKey.
</p>

<h4>Получение истории забегов</h4>

<ul>
  <li><code>GET /api/runs?Page=1&amp;Size=20&amp;NewestFirst=true</code> — история забегов с пагинацией и сортировкой.</li>
  <li><code>GET /api/runs/{id}</code> — подробная информация о конкретном забеге.</li>
  <li><code>GET /api/runs/best</code> — лучший результат игрока.</li>
</ul>

<p>
  Все забеги привязаны к авторизованному игроку.
  Сервер самостоятельно определяет владельца данных на основании JWT.
</p>

<hr>

<h2>🧪 ТЕСТИРОВАНИЕ</h2>

<p>Проект покрыт модульными тестами для доменных сущностей (GameTest.Domain.Tests).</p>

<strong>Запуск тестов:</strong>

<pre>
dotnet test GameTest.Domain.Tests
</pre>

<hr>

<h2>🛠️ УСТАНОВКА И ЗАПУСК</h2>

<h3>1. Клонировать репозиторий</h3>

<pre>
git clone https://github.com/Nikita-Denisenko/GameTest.git
cd GameTest
</pre>

<h3>2. Настроить базу данных (Docker)</h3>

<pre>
docker-compose up -d
</pre>

<p>Или вручную:</p>

<pre>
docker run -d --name gametest-mysql -e MYSQL_DATABASE=gametest -e MYSQL_USER=gametest -e MYSQL_PASSWORD=gametest_password -e MYSQL_ROOT_PASSWORD=root_password -p 3307:3306 mysql:8.0
</pre>

<h3>3. Настроить appsettings.json</h3>

<pre>
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3307;Database=gametest;User=root;Password=root_password;"
  },
  "Jwt": {
    "Key": "your-super-secret-key-at-least-32-characters-long",
    "Issuer": "gametest-api"
  }
}
</pre>

<h3>4. Применить миграции</h3>

<pre>
dotnet ef database update --project GameTest.Infrastructure --startup-project GameTest.API
</pre>

<h3>5. Запустить API</h3>

<pre>
cd GameTest.API
dotnet run
</pre>

<hr>

<h2>📦 УСТАНОВКА ПАКЕТОВ</h2>

<h3>GameTest.API</h3>

<pre>
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 9.0.0
dotnet add package Swashbuckle.AspNetCore --version 7.2.0
</pre>

<h3>GameTest.Application</h3>

<pre>
dotnet add package MediatR --version 12.4.1
dotnet add package FluentValidation --version 11.11.0
</pre>

<h3>GameTest.Infrastructure</h3>

<pre>
dotnet add package Microsoft.EntityFrameworkCore --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.0
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 9.0.0-preview.1
</pre>

<h3>GameTest.Domain.Tests</h3>

<pre>
dotnet add package xunit --version 2.6.6
dotnet add package xunit.runner.visualstudio --version 2.5.6
dotnet add package Moq --version 4.20.70
dotnet add package FluentAssertions --version 6.12.0
</pre>

<hr>

<h2>💡 КЛЮЧЕВЫЕ ФИЧИ</h2>

<ul>
  <li><strong>CQRS + MediatR</strong> — разделение команд и запросов с использованием отдельных обработчиков.</li>
  <li><strong>Clean Architecture</strong> — разделение приложения на слои с направлением зависимостей внутрь.</li>
  <li><strong>DDD</strong> — доменные сущности, Value Objects и бизнес-правила предметной области.</li>
  <li><strong>Система прогрессии</strong> — развитие предметов, юнитов и оружия через улучшение уровней и характеристик.</li>
  <li><strong>Idempotency</strong> — защита от повторной обработки забегов.</li>
  <li><strong>Подготовка забега</strong> — формирование единой модели стартового игрового состояния для Unity-клиента.</li>
  <li><strong>JWT Authentication</strong> — аутентификация и авторизация игроков.</li>
  <li><strong>Глобальная обработка ошибок</strong> — централизованная обработка исключений через middleware.</li>
  <li><strong>Domain Tests</strong> — модульное тестирование доменной логики с использованием xUnit.</li>
</ul>

<hr>

<p align="center"><strong>Разработчик:</strong> Денисенко Никита</p>
<p align="center">Backend API для интеграции с клиентской частью на Unity.</p>
