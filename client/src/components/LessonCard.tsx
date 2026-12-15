import { CarFront, Clock3, Heart, MapPin, Users, Video } from "lucide-react";
import type { Lesson } from "../types";

export const typeLabels = {
  theory: "Теория",
  drive: "Вождение",
  online: "Онлайн",
};

const priceFormat = new Intl.NumberFormat("ru-RU", { useGrouping: true });

function Details({ lesson }: { lesson: Lesson }) {
  switch (lesson.type) {
    case "theory":
      return <span><MapPin />Аудитория {lesson.classroom}</span>;
    case "drive":
      return <span><CarFront />{lesson.carBrand}</span>;
    case "online":
      return <a href={lesson.url} target="_blank" rel="noreferrer" title="Учебная ссылка">
        <Video />Google Meet
      </a>;
  }
}

type Props = {
  lesson: Lesson;
  favorite: boolean;
  onToggle: () => void;
};

export function LessonCard({ lesson, favorite, onToggle }: Props) {
  return (
    <article className="card">
      <img className="art" src={`/images/${lesson.id}.svg`} alt="" />
      <div className="info">
        <span className={`badge ${lesson.type}`}>{typeLabels[lesson.type]}</span>
        <h2>{lesson.topic}</h2>
        <div className="meta">
          <span><Clock3 />{lesson.durationMinutes} мин</span>
          <Details lesson={lesson} />
          <span><Users />Свободно {lesson.seatsAvailable} из {lesson.capacity}</span>
        </div>
      </div>
      <strong className="price">{priceFormat.format(lesson.price)} руб.</strong>
      <button className="heart" aria-pressed={favorite} onClick={onToggle}
        title={favorite ? "Убрать из избранного" : "В избранное"}
        aria-label={`Избранное · ${lesson.topic}`}>
        <Heart fill={favorite ? "currentColor" : "none"} />
      </button>
    </article>
  );
}
