import type { Lesson } from "./types";

// В ЛР 3.1 это начальные данные из docs/contract.md. Запросов к серверу пока нет.
export const lessons: Lesson[] = [
  {
    id: "l-1", type: "theory", topic: "Правила ПДД", classroom: 122,
    durationMinutes: 90, price: 500, capacity: 20, seatsAvailable: 20,
  },
  {
    id: "l-2", type: "theory", topic: "Дорожные знаки и разметка", classroom: 124,
    durationMinutes: 90, price: 1500, capacity: 20, seatsAvailable: 20,
  },
  {
    id: "l-3", type: "drive", topic: "Параллельная парковка", carBrand: "BMW",
    durationMinutes: 45, price: 1200, capacity: 1, seatsAvailable: 1,
  },
  {
    id: "l-4", type: "drive", topic: "Заезд в гараж", carBrand: "Audi",
    durationMinutes: 45, price: 1000, capacity: 1, seatsAvailable: 1,
  },
  {
    id: "l-5", type: "online", topic: "Повторение ПДД",
    url: "https://meet.google.com/abc-defg-hij",
    durationMinutes: 90, price: 2000, capacity: 50, seatsAvailable: 50,
  },
];
