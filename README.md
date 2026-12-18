# Klubnika Cars · Автошкола

ООП, вариант 21, лабораторные 3.1–3.12. React и TypeScript показывают расписание. ASP.NET Core хранит занятия и записи в памяти. Один инструктор не может вести два занятия одновременно.

## Какую папку открыть

В общем архиве или после объединения веток откройте папку, где рядом лежат `server/`, `client/` и `docs/`. Все команды ниже начинаются в ней. Нужны Git, Node.js 22.15+ (22.x) или 24 LTS с npm, для сервера .NET 10 SDK. При первом восстановлении зависимостей нужен интернет.

Клиент живёт в `feature/client`. Сервер участник пары публикует отдельно в `feature/server`. До объединения можно открыть два терминала в двух клонах. Для серверных команд нужен обновлённый проект с папкой `server/KlubnikaCars/Api`. Если на GitHub его ещё нет, используйте общий архив или примените предоставленный пакет сервера в чистом клоне серверной ветки.

```sh
git clone -b feature/client https://github.com/FedorPepsi/klubnika-cars-v2.git school-ui
git clone -b feature/server https://github.com/FedorPepsi/klubnika-cars-v2.git school-api
```

В этом случае открывайте первый терминал в `school-api`, второй в `school-ui`. После объединения достаточно одного клона `git clone -b main https://github.com/FedorPepsi/klubnika-cars-v2.git`.

## Первый терминал · сервер

```sh
dotnet --version
dotnet build server/KlubnikaCars.slnx -c Release
dotnet test server/KlubnikaCars.slnx -c Release --no-build
dotnet run --project server/KlubnikaCars -c Release --no-build -- --demo
```

В консоли появятся восемь занятий. Откройте [список JSON](http://127.0.0.1:8080/api/lessons). Без `--demo` расписание при запуске пустое. В обоих режимах доступны три ученика и три инструктора. F5 сохраняет данные. Перезапуск сервера сбрасывает изменения.

## Второй терминал · клиент

```sh
cd client
npm ci
npm test
npm run lint
npm run build
npm run dev -- --host 127.0.0.1 --port 5173 --strictPort
```

Откройте [каталог](http://127.0.0.1:5173/). Запросы к `/api` идут через прокси Vite на `127.0.0.1:8080`. Переменные окружения, ключи и база данных не нужны. Чтобы остановить приложения, нажмите Ctrl+C в обоих окнах. Повторный запуск требует только последней команды из каждого блока, если сборка и зависимости не менялись.

## Ранние лабораторные и защита

- `dotnet run --project server/KlubnikaCars -- --lab1` печатает пять занятий, результаты записи и ошибки, создаёт журнал `server/KlubnikaCars/school.log` и завершает процесс.
- `dotnet run --project server/KlubnikaCars -- --lab1 --export "$PWD/client/public/items.json"` обновляет учебный JSON в общей копии. Запускайте из корня с обеими папками в терминале macOS, Bash или PowerShell. Подстановка `$PWD` передаёт программе полный путь.
- [Режим файла](http://127.0.0.1:5173/?file=1) показывает пять карточек без API. Обычно он отключён. В нём нет изменения серверных данных.
- [Контракт и правила](docs/contract.md) · [Сценарий на семь минут](docs/demo.md) · [Проверки, карта кода и вклад](docs/review.md).

Если npm пишет ENOENT, проверьте, что терминал открыт в `client`. Если порт занят, остановите предыдущий экземпляр программы. При ошибке соединения проверьте адрес JSON, запустите сервер и нажмите «Повторить».
