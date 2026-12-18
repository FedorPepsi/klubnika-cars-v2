export type Person = { id: string; name: string };
export type People = { students: Person[]; instructors: Person[] };

type Common = {
  topic: string;
  startsAt: string;
  instructorId: string;
  durationMinutes: number;
  price: number;
  capacity: number;
};

export type LessonDraft = Common & (
  | { type: "theory"; classroom: number }
  | { type: "drive"; carBrand: string }
  | { type: "online"; url: string }
);

export type Lesson = Readonly<LessonDraft & { id: string; seatsAvailable: number }>;

export type Enrollment = Readonly<{
  id: string;
  lessonId: string;
  studentId: string;
  createdAt: string;
  cancelledAt?: string;
}>;

export const typeLabels: Record<Lesson["type"], string> = {
  theory: "Теория",
  drive: "Вождение",
  online: "Онлайн",
};
