type LessonBase = {
  id: string;
  topic: string;
  durationMinutes: number;
  price: number;
  capacity: number;
  seatsAvailable: number;
};

// По полю type TypeScript определяет, какое дополнительное поле доступно.
export type Lesson = LessonBase & (
  | { type: "theory"; classroom: number }
  | { type: "drive"; carBrand: string }
  | { type: "online"; url: string }
);
