import { useSyncExternalStore } from "react";
import { api, ApiClient, errorText } from "../api/ApiClient";
import type { Lesson, LessonDraft, Enrollment, People, Person } from "../types";

type State = Readonly<{
  lessons: readonly Lesson[];
  enrollments: readonly Enrollment[];
  students: readonly Readonly<Person>[];
  instructors: readonly Readonly<Person>[];
  loading: boolean;
  pending: boolean;
  error: string;
}>;

function freezeList<T extends object>(items: T[]) {
  return Object.freeze(items.map(item => Object.freeze(item)));
}

export class SchoolStore {
  readonly #client: ApiClient;
  #state: State = Object.freeze({
    lessons: Object.freeze([]), enrollments: Object.freeze([]),
    students: Object.freeze([]), instructors: Object.freeze([]),
    loading: true, pending: false, error: "",
  });
  #listeners = new Set<() => void>();

  constructor(client: ApiClient) { this.#client = client; }

  subscribe = (listener: () => void) => {
    this.#listeners.add(listener);
    return () => { this.#listeners.delete(listener); };
  };

  getSnapshot = () => this.#state;

  #set(changes: Partial<State>) {
    this.#state = Object.freeze({ ...this.#state, ...changes });
    this.#listeners.forEach(notify => notify());
  }

  async load() {
    if (this.#state.pending) return;
    this.#set({ loading: true, error: "", pending: true });
    await this.#refresh();
    this.#set({ pending: false });
  }

  async #refresh() {
    try {
      const [lessons, enrollments, people] = await Promise.all([
        this.#client.get<Lesson[]>("/lessons"),
        this.#client.get<Enrollment[]>("/enrollments"),
        this.#client.get<People>("/people"),
      ]);
      this.#set({
        lessons: freezeList(lessons), enrollments: freezeList(enrollments),
        students: freezeList(people.students), instructors: freezeList(people.instructors),
        loading: false, error: "",
      });
    } catch (error) {
      this.#set({ loading: false, error: errorText(error) });
    }
  }

  // Флаг ставится до первого await. Второй клик не отправит запрос.
  async #change(request: () => Promise<unknown>) {
    if (this.#state.pending) return;
    this.#set({ pending: true });
    try {
      await request();
      await this.#refresh();
    } finally {
      this.#set({ pending: false });
    }
  }

  save(data: LessonDraft, id?: string) {
    return this.#change(() => id
      ? this.#client.patch<Lesson>("/lessons/" + id, data)
      : this.#client.create<Lesson>("/lessons", data));
  }

  remove(id: string) {
    return this.#change(() => this.#client.remove("/lessons/" + id));
  }

  enroll(lessonId: string, studentId: string) {
    return this.#change(() => this.#client.create<Enrollment>("/enrollments", { lessonId, studentId }));
  }

  cancel(id: string) {
    return this.#change(() => this.#client.create<Enrollment>("/enrollments/" + id + "/cancel"));
  }
}

export const school = new SchoolStore(api);
export function useSchool() {
  return useSyncExternalStore(school.subscribe, school.getSnapshot);
}
