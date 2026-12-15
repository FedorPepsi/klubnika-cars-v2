import { useState } from "react";
import { Heart } from "lucide-react";
import { LessonCard, typeLabels } from "./components/LessonCard";
import { lessons } from "./lessons";
import type { Lesson } from "./types";

type Filter = "all" | Lesson["type"];
const filters: Filter[] = ["all", "theory", "drive", "online"];

export default function App() {
  const [filter, setFilter] = useState<Filter>("all");
  const [favorites, setFavorites] = useState<string[]>([]);
  const [onlyFavorites, setOnlyFavorites] = useState(false);

  function toggleFavorite(id: string) {
    setFavorites(previous => previous.includes(id)
      ? previous.filter(item => item !== id)
      : [...previous, id]);
  }

  function showCatalog() {
    setOnlyFavorites(false);
    setFilter("all");
  }

  const visible = lessons.filter(lesson =>
    (filter === "all" || lesson.type === filter) &&
    (!onlyFavorites || favorites.includes(lesson.id))
  );

  return (
    <>
      <header>
        <div className="wrap bar">
          <button className="brand" onClick={showCatalog} aria-label="Все занятия">
            <img src="/berry.svg" alt="" />Klubnika Cars
          </button>
          <span className="school">Автошкола</span>
          <button className="saved" aria-pressed={onlyFavorites}
            onClick={() => { setOnlyFavorites(!onlyFavorites); setFilter("all"); }}>
            <Heart /> Избранное <span>{favorites.length}</span>
          </button>
        </div>
      </header>
      <main className="wrap">
        <div className="heading">
          <h1>{onlyFavorites ? "Избранное" : "Каталог занятий"}</h1>
          <div className="filters" role="group" aria-label="Вид занятия">
            {filters.map(type => (
              <button key={type} onClick={() => setFilter(type)} aria-pressed={type === filter}>
                {type === "all" ? "Все" : typeLabels[type]}
              </button>
            ))}
          </div>
        </div>
        <section className="catalog" aria-label="Занятия">
          {visible.map(lesson => (
            <LessonCard key={lesson.id} lesson={lesson}
              favorite={favorites.includes(lesson.id)}
              onToggle={() => toggleFavorite(lesson.id)} />
          ))}
          {visible.length === 0 && (
            <div className="empty">
              <Heart />
              <h2>{favorites.length ? "В этой категории пока пусто" : "Здесь появятся избранные занятия"}</h2>
              <p>Нажмите на сердечко в каталоге, чтобы добавить занятие в избранное до перезагрузки страницы.</p>
              <button onClick={showCatalog}>Показать все занятия</button>
            </div>
          )}
        </section>
      </main>
    </>
  );
}
