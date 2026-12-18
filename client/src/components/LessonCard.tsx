import { CarFront, Clock3, Heart, MapPin, Pencil, Trash2, Users, Video } from "lucide-react";
import { typeLabels, type Lesson } from "../types";

const priceFormat = new Intl.NumberFormat("ru-RU", { useGrouping: true });
const dateFormat = new Intl.DateTimeFormat("ru-RU", {
  day: "numeric", month: "short", year: "numeric", hour: "2-digit", minute: "2-digit",
});

function Details({ lesson }: { lesson: Lesson }) {
  switch (lesson.type) {
    case "theory":
      return <span><MapPin />Аудитория {lesson.classroom}</span>;
    case "drive":
      return <span><CarFront />{lesson.carBrand}</span>;
    case "online":
      return <a href={lesson.url} target="_blank" rel="noreferrer"><Video />Встреча</a>;
    default: {
      const unknownType: never = lesson;
      throw new Error("Неизвестный вид занятия " + JSON.stringify(unknownType));
    }
  }
}

export type CardActions = {
  instructor: string;
  booked: boolean;
  pending: boolean;
  onBooking: () => void;
  onEdit: () => void;
  onDelete: () => void;
};

type Props = {
  lesson: Lesson;
  favorite: boolean;
  onToggle: () => void;
  actions?: CardActions;
};

function imageName(lesson: Lesson) {
  if (lesson.type === "theory") return lesson.id === "l-2" ? "l-2" : "l-1";
  if (lesson.type === "drive") return lesson.id === "l-4" ? "l-4" : "l-3";
  return "l-5";
}

export function LessonCard({ lesson, favorite, onToggle, actions }: Props) {
  const full = lesson.seatsAvailable === 0;
  const occupied = lesson.seatsAvailable < lesson.capacity;
  const bookingLabel = actions?.booked ? "Отменить запись" : full ? "Нет мест" : "Записаться";
  const tip = occupied ? "Сначала отмените записи учеников" : "";

  return <article className="card">
    <img className="art" src={`/images/${imageName(lesson)}.svg`} alt="" />
    <div className="info">
      <div className="when">
        <span className={`badge ${lesson.type}`}>{typeLabels[lesson.type]}</span>
        <time dateTime={lesson.startsAt}>{dateFormat.format(new Date(lesson.startsAt))}</time>
      </div>
      <h2>{lesson.topic}</h2>
      <div className="meta">
        <span><Clock3 />{lesson.durationMinutes} мин</span>
        <Details lesson={lesson} />
        <span><Users />Свободно {lesson.seatsAvailable} из {lesson.capacity}</span>
        {actions && <span>{actions.instructor}</span>}
      </div>
    </div>
    <strong className="price">{priceFormat.format(lesson.price)} руб.</strong>
    <div className="tools">
      {actions && <>
        <button title={tip || "Изменить"} aria-label={"Изменить " + lesson.topic}
          onClick={actions.onEdit} disabled={occupied || actions.pending}><Pencil /></button>
        <button title={tip || "Удалить"} aria-label={"Удалить " + lesson.topic}
          onClick={actions.onDelete} disabled={occupied || actions.pending}><Trash2 /></button>
      </>}
      <button aria-pressed={favorite} onClick={onToggle} title="Избранное"
        aria-label={"Избранное · " + lesson.topic}><Heart fill={favorite ? "currentColor" : "none"} /></button>
    </div>
    {actions && <button className={actions.booked ? "cancel" : "book"}
      disabled={actions.pending || (full && !actions.booked)}
      onClick={event => {
        // При быстром ответе второй щелчок мог бы сразу отменить запись.
        if (event.detail <= 1) actions.onBooking();
      }}>
      {bookingLabel}
    </button>}
  </article>;
}
