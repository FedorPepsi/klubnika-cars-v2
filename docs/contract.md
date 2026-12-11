# Контракт (ЛР 3.1–3.2)

Имена полей — camelCase (так их по умолчанию отдаёт ASP.NET Core).

## Lesson (занятие)

| Поле            | Тип    | Правило                                   |
|-----------------|--------|-------------------------------------------|
| id              | string | `l-<номер>`, выдаёт сервер                |
| type            | string | `theory` / `drive` / `online`             |
| topic           | string | не пустая                                 |
| durationMinutes | number | > 0                                       |
| price           | number | >= 0 (руб.)                               |
| capacity        | number | >= 1                                      |
| seatsAvailable  | number | 0..capacity, меняется записью и отменой   |

Дополнительные поля по типам:
- theory: `classroom` (number, > 0)
- drive: `carBrand` (string, не пустая)
- online: `url` (string, не пустая)

## Методы
- `Enroll()` возвращает false, если мест нет (ожидаемый отказ, не исключение)
- `CancelEnrollment()` бросает исключение, если никто не записан

## Тестовые данные (одинаковые на клиенте и сервере)

| id  | type   | topic                     | min | price | capacity | доп. поле                                |
|-----|--------|---------------------------|-----|-------|----------|------------------------------------------|
| l-1 | theory | Правила ПДД               | 90  | 500   | 20       | classroom 122                            |
| l-2 | theory | Дорожные знаки и разметка | 90  | 1500  | 20       | classroom 124                            |
| l-3 | drive  | Параллельная парковка     | 45  | 1200  | 1        | carBrand BMW                             |
| l-4 | drive  | Заезд в гараж             | 45  | 1000  | 1        | carBrand Audi                            |
| l-5 | online | Повторение ПДД            | 90  | 2000  | 50       | url https://meet.google.com/abc-defg-hij |

## Участники (пока только на сервере, в консоли)
Student, Instructor, Teacher. На клиенте появятся позже.

## Планы
- Для правила варианта («инструктор не ведёт два занятия сразу», ЛР 3.9) у занятия
  появятся `startsAt` и ведущий.
- Коды ошибок: VALIDATION = 400, NOT_FOUND = 404, CONFLICT = 409, INTERNAL = 500.