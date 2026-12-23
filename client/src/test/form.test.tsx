import { LessonCard } from "../components/LessonCard";
import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { expect, it, vi } from "vitest";
import { ApiError } from "../api/ApiClient";
import { ErrorBoundary } from "../components/ErrorBoundary";
import { LessonForm } from "../components/LessonForm";
import type { Lesson } from "../types";

const teachers = [{ id: "i-1", name: "Анна" }];
const lesson: Lesson = {
  id: "l-1", type: "theory", topic: "ПДД", startsAt: "2027-02-01T10:00",
  durationMinutes: 45, price: 0, capacity: 1, seatsAvailable: 1, instructorId: "i-1", classroom: 42,
};

it("не отправляет пустую форму, отмечает каждое поле", async () => {
  const user = userEvent.setup();
  const save = vi.fn();
  render(<LessonForm instructors={teachers} onSave={save} onClose={vi.fn()} />);
  await user.click(screen.getByText("Сохранить"));
  expect(screen.getByText("Укажите тему занятия.")).toBeInTheDocument();
  expect(screen.getAllByText(/Введите целое число/)).toHaveLength(4);
  expect(screen.getByText("Укажите дату и время.")).toBeInTheDocument();
  expect(save).not.toHaveBeenCalled();
});

it("принимает цену ноль, но не ноль мест", async () => {
  const user = userEvent.setup();
  const save = vi.fn();
  render(<LessonForm lesson={lesson} instructors={teachers} onSave={save} onClose={vi.fn()} />);
  await user.click(screen.getByText("Сохранить"));
  expect(save).toHaveBeenCalledWith(expect.objectContaining({ price: 0, capacity: 1 }));
  const places = screen.getByLabelText("Мест");
  await user.clear(places);
  await user.type(places, "0");
  await user.click(screen.getByText("Сохранить"));
  expect(screen.getByText("Введите целое число от 1.")).toBeInTheDocument();
  expect(save).toHaveBeenCalledTimes(1);
});

it("показывает ответ 400 под полем и конфликт 409 над кнопками", async () => {
  const user = userEvent.setup();
  const save = vi.fn()
    .mockRejectedValueOnce(new ApiError(400, "VALIDATION", "Проверьте поля", { topic: "Тема пуста" }))
    .mockRejectedValueOnce(new ApiError(409, "CONFLICT", "Инструктор занят"));
  render(<LessonForm lesson={lesson} instructors={teachers} onSave={save} onClose={vi.fn()} />);
  await user.click(screen.getByText("Сохранить"));
  expect(screen.getByText("Тема пуста")).toBeInTheDocument();
  await user.click(screen.getByText("Сохранить"));
  expect(screen.getByRole("alert")).toHaveTextContent("Конфликт. Инструктор занят");
});

it("при сбое компонента остальная страница работает", () => {
  function BadCard(): never { throw new Error("Проверка"); }
  vi.spyOn(console, "error").mockImplementation(() => undefined);
  render(<><h1>Каталог</h1><ErrorBoundary><BadCard /></ErrorBoundary></>);
  expect(screen.getByRole("heading")).toHaveTextContent("Каталог");
  expect(screen.getByRole("alert")).toHaveTextContent("Раздел не удалось отобразить");
});

it("быстрый двойной клик по карточке вызывает действие один раз", async () => {
  const user = userEvent.setup();
  const onBooking = vi.fn();
  const actions = {
    instructor: "Анна", booked: false, pending: false, onBooking,
    onEdit: vi.fn(), onDelete: vi.fn(),
  };
  render(<LessonCard lesson={lesson} favorite={false} onToggle={vi.fn()} actions={actions} />);
  await user.dblClick(screen.getByText("Записаться"));
  expect(onBooking).toHaveBeenCalledTimes(1);
});
