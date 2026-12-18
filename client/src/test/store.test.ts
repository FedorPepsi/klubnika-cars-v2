import { expect, it, vi } from "vitest";
import { selectLessons } from "../App";
import { ApiClient } from "../api/ApiClient";
import { SchoolStore } from "../store/SchoolStore";
import type { Lesson } from "../types";

const lesson: Lesson = {
  id: "l-1", type: "drive", topic: "Парковка", startsAt: "2027-02-01T10:00",
  durationMinutes: 45, price: 100, capacity: 1, seatsAvailable: 1, instructorId: "i-1", carBrand: "BMW",
};

function responses() {
  const request = vi.fn()
    .mockResolvedValueOnce(Response.json([lesson]))
    .mockResolvedValueOnce(Response.json([]))
    .mockResolvedValueOnce(Response.json({ students: [], instructors: [] }));
  vi.stubGlobal("fetch", request);
  return request;
}

it("сохраняет ссылку на снимок и уведомляет только подписанных", async () => {
  responses();
  const store = new SchoolStore(new ApiClient("/api"));
  const listener = vi.fn();
  const unsubscribe = store.subscribe(listener);
  const old = store.getSnapshot();
  await store.load();
  const state = store.getSnapshot();
  expect(old).not.toBe(state);
  expect(state).toBe(store.getSnapshot());
  expect(Object.isFrozen(state.lessons[0])).toBe(true);
  expect(listener).toHaveBeenCalled();
  unsubscribe();
  listener.mockClear();
  responses();
  await store.load();
  expect(listener).not.toHaveBeenCalled();
});

it("дважды нажали на запись, ушёл один POST", async () => {
  const store = new SchoolStore(new ApiClient("/api"));
  const request = vi.fn().mockResolvedValueOnce(Response.json({ id: "e-1" }, { status: 201 }))
    .mockResolvedValueOnce(Response.json([{ ...lesson, seatsAvailable: 0 }]))
    .mockResolvedValueOnce(Response.json([{ id: "e-1", lessonId: "l-1", studentId: "s-1" }]))
    .mockResolvedValueOnce(Response.json({ students: [], instructors: [] }));
  vi.stubGlobal("fetch", request);
  const first = store.enroll("l-1", "s-1");
  expect(store.getSnapshot().pending).toBe(true);
  await Promise.all([first, store.enroll("l-1", "s-1")]);
  expect(request.mock.calls.filter(call => call[1].method === "POST")).toHaveLength(1);
  expect(store.getSnapshot().lessons[0].seatsAvailable).toBe(0);
  expect(store.getSnapshot().pending).toBe(false);
});

it("после сбоя разрешает повторную загрузку", async () => {
  const store = new SchoolStore(new ApiClient("/api"));
  vi.stubGlobal("fetch", vi.fn().mockRejectedValue(new Error("offline")));
  await store.load();
  expect(store.getSnapshot().error).toContain("Нет связи");
  responses();
  await store.load();
  expect(store.getSnapshot().error).toBe("");
  expect(store.getSnapshot().lessons).toHaveLength(1);
});

it("ищет без учёта регистра и сортирует по времени", () => {
  const early = { ...lesson, startsAt: "2027-01-31T12:00", id: "l-2" };
  expect(selectLessons([lesson, early], " ПАРК ", "all")).toEqual([early, lesson]);
  expect(selectLessons([lesson], "", "online")).toEqual([]);
});
