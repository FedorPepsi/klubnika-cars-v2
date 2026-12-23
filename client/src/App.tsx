import { useEffect, useRef, useState } from "react";

import { useFetch } from "./api/useFetch";
import { errorText } from "./api/ApiClient";
import { ErrorBoundary } from "./components/ErrorBoundary";
import { LessonList } from "./components/LessonList";
import { LessonForm } from "./components/LessonForm";
import type { CardActions } from "./components/LessonCard";
import { school, useSchool } from "./store/SchoolStore";
import { typeLabels, type Lesson, type LessonDraft } from "./types";

type Filter = "all" | Lesson["type"];
const filters: Filter[] = ["all", "theory", "drive", "online"];

export function selectLessons(lessons: readonly Lesson[], query: string, filter: Filter) {
  const part = query.trim().toLowerCase();
  return lessons.filter(lesson =>
    (filter === "all" || lesson.type === filter) && lesson.topic.toLowerCase().includes(part)
  ).sort((a, b) => {
    const left = a.startsAt + a.id;
    const right = b.startsAt + b.id;
    return left < right ? -1 : left > right ? 1 : 0;
  });
}

function FileCatalog() {
  const { data, error, retry } = useFetch<Lesson[]>("/items.json");
  return <Catalog lessons={data ?? []} loading={!data && !error} error={error} reload={retry} />;
}

function OnlineCatalog() {
  const state = useSchool();
  useEffect(() => { void school.load(); }, []);
  return <Catalog lessons={state.lessons} loading={state.loading}
    error={state.error} reload={() => school.load()} state={state} />;
}

type Props = {
  lessons: readonly Lesson[];
  loading: boolean;
  error: string;
  reload: () => void;
  state?: ReturnType<typeof useSchool>;
};

function Catalog({ lessons, loading, error, reload, state }: Props) {
  const [query, setQuery] = useState("");
  const [filter, setFilter] = useState<Filter>("all");
  const [favorites, setFavorites] = useState<string[]>([]);
  const [savedOnly, setSavedOnly] = useState(false);
  const [mineOnly, setMineOnly] = useState(false);
  const [selected, setSelected] = useState("");
  const [message, setMessage] = useState("");
  const [editor, setEditor] = useState<{ lesson?: Lesson } | null>(null);
  const studentId = selected || state?.students[0]?.id || "";
  const dialog = useRef<HTMLDialogElement>(null);

  function booking(id: string) {
    return state?.enrollments.find(e => e.lessonId === id && e.studentId === studentId && !e.cancelledAt);
  }

  const visible = selectLessons(lessons, query, filter).filter(lesson =>
    (!savedOnly || favorites.includes(lesson.id)) && (!mineOnly || booking(lesson.id))
  );

  function reset() {
    setQuery("");
    setFilter("all");
    setSavedOnly(false);
    setMineOnly(false);
    setMessage("");
  }

  function toggleFavorite(id: string) {
    setFavorites(previous => previous.includes(id)
      ? previous.filter(item => item !== id)
      : [...previous, id]);
  }

  function edit(lesson?: Lesson) {
    setEditor({ lesson });
    dialog.current?.showModal();
  }

  async function save(draft: LessonDraft) {
    await school.save(draft, editor?.lesson?.id);
    dialog.current?.close();
    reset();
  }

  async function run(action: () => Promise<void>) {
    setMessage("");
    try { await action(); }
    catch (reason) {
      setMessage(errorText(reason));
      reload();
    }
  }

  function actions(lesson: Lesson): CardActions | undefined {
    if (!state) return;
    const entry = booking(lesson.id);
    return {
      instructor: state.instructors.find(i => i.id === lesson.instructorId)?.name ?? "",
      booked: Boolean(entry),
      pending: state.pending,
      onBooking: () => run(() => entry ? school.cancel(entry.id) : school.enroll(lesson.id, studentId)),
      onEdit: () => edit(lesson),
      onDelete: () => {
        if (window.confirm("Удалить занятие «" + lesson.topic + "»?")) {
          void run(async () => {
            await school.remove(lesson.id);
            setFavorites(ids => ids.filter(id => id !== lesson.id));
          });
        }
      },
    };
  }

  return <>
    <header>
      <button className="brand" onClick={reset} aria-label="Все занятия">
        <img src="/berry.svg" alt="" />
        <span><small>Автошкола</small>Klubnika Cars</span>
      </button>
      <div className="bar">
        <button className="link" disabled={loading || state?.pending}
          onClick={() => { setMessage(""); reload(); }}>Обновить</button>
        <span>Показано {visible.length} из {lessons.length}</span>
        {state && state.students.length > 0 && <label>Ученик
          <select aria-label="Ученик" value={studentId} disabled={state.pending}
            onChange={event => { setSelected(event.target.value); setMessage(""); }}>
            {state.students.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
          </select>
        </label>}
      </div>
    </header>
    <div className="page">
      <aside>
        <nav className="panel">
          <h2>Меню сайта</h2>
          <button aria-pressed={!mineOnly && !savedOnly} onClick={reset}>Каталог занятий</button>
          {state && <button aria-pressed={mineOnly} onClick={() => { reset(); setMineOnly(!mineOnly); }}>
            Мои записи
          </button>}
          <button aria-pressed={savedOnly} onClick={() => { reset(); setSavedOnly(!savedOnly); }}>
            Избранное ({lessons.filter(l => favorites.includes(l.id)).length})
          </button>
        </nav>
        <div className="panel filters" role="group" aria-label="Вид занятия">
          <h2>Вид занятия</h2>
          {filters.map(type => <button key={type} onClick={() => setFilter(type)} aria-pressed={type === filter}>
            {type === "all" ? "Все" : typeLabels[type]}
          </button>)}
        </div>
        <div className="panel search">
          <h2><label htmlFor="query">Поиск по теме</label></h2>
          <input type="search" id="query" aria-label="Поиск по теме" placeholder="Поиск по теме" value={query} onChange={event => setQuery(event.target.value)} />
          <button disabled={!query} onClick={() => setQuery("")}>Очистить</button>
        </div>
      </aside>
      <main>
        <div className="heading">
          <h1>{mineOnly ? "Мои записи" : savedOnly ? "Избранное" : "Каталог занятий"}</h1>
          {state && <button onClick={() => edit()} disabled={state.pending || Boolean(error)}>
            Добавить занятие
          </button>}
        </div>
        {message && <p role="alert">{message}</p>}
        <ErrorBoundary>
          <LessonList>
            {loading ? <LessonList.Empty>Загрузка…</LessonList.Empty>
              : error ? <LessonList.Empty>
                <p role="alert">{error}</p><button className="outline" onClick={reload}>Повторить</button>
                {state && <p><a href="/?file=1">Открыть пять примеров из файла</a></p>}
              </LessonList.Empty>
              : visible.length === 0 ? <LessonList.Empty>
                <h2>{lessons.length ? "Занятий по этому фильтру нет" : "Каталог пуст"}</h2>
                {lessons.length ? <button className="outline" onClick={reset}>Показать все занятия</button>
                  : <p>{state ? "Добавьте первое занятие." : "Проверьте содержимое items.json."}</p>}
              </LessonList.Empty>
              : visible.map(lesson => <LessonList.Row key={lesson.id} lesson={lesson} actions={actions(lesson)}
                favorite={favorites.includes(lesson.id)} onToggle={() => toggleFavorite(lesson.id)} />)}
          </LessonList>
        </ErrorBoundary>
        <dialog ref={dialog} aria-labelledby="form-title" onClose={() => setEditor(null)}
          onCancel={event => { if (state?.pending) event.preventDefault(); }}>
          {editor && state && <ErrorBoundary>
            <LessonForm lesson={editor.lesson} instructors={state.instructors}
              onSave={save} onClose={() => dialog.current?.close()} />
          </ErrorBoundary>}
        </dialog>
      </main>
    </div>
    <footer>Автошкола «Klubnika Cars» · г. Минск</footer>
  </>;
}

export default function App() {
  return new URLSearchParams(location.search).has("file") ? <FileCatalog /> : <OnlineCatalog />;
}
