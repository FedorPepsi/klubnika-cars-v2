import { useState, type FormEvent } from "react";
import { X } from "lucide-react";
import { ApiError, errorText } from "../api/ApiClient";
import { typeLabels, type Lesson, type LessonDraft, type Person } from "../types";

type Props = {
  lesson?: Lesson;
  instructors: readonly Person[];
  onSave: (draft: LessonDraft) => Promise<void>;
  onClose: () => void;
};

type Errors = Record<string, string>;
const maxInt = 2147483647;

// Пустое поле цены и бесплатное занятие различаются.
function readDraft(form: FormData, errors: Errors): LessonDraft {
  function text(name: string) { return String(form.get(name) ?? "").trim(); }
  function number(name: string, min: number) {
    const value = Number(text(name));
    if (!text(name) || !Number.isInteger(value) || value < min || value > maxInt)
      errors[name] = "Введите целое число от " + min + ".";
    return value;
  }

  const common = {
    topic: text("topic"), startsAt: text("startsAt"), instructorId: text("instructorId"),
    durationMinutes: number("durationMinutes", 1), capacity: number("capacity", 1),
    price: number("price", 0),
  };
  if (!common.topic) errors.topic = "Укажите тему занятия.";
  if (!common.instructorId) errors.instructorId = "Выберите инструктора.";
  if (!common.startsAt || common.startsAt.length !== 16) errors.startsAt = "Укажите дату и время.";
  else {
    const start = Date.parse(common.startsAt + "Z");
    const lastMinute = Date.parse("9999-12-31T23:59Z");
    if (common.durationMinutes > (lastMinute - start) / 60000)
      errors.durationMinutes = "Занятие заканчивается за пределами календаря.";
  }

  if (text("type") === "drive") {
    const carBrand = text("carBrand");
    if (!carBrand) errors.carBrand = "Укажите марку автомобиля.";
    return { ...common, type: "drive", carBrand };
  }
  if (text("type") === "online") {
    const url = text("url");
    if (!URL.canParse(url) || new URL(url).protocol !== "https:")
      errors.url = "Укажите ссылку https:// на занятие.";
    return { ...common, type: "online", url };
  }
  return { ...common, type: "theory", classroom: number("classroom", 1) };
}

export function LessonForm({ lesson, instructors, onSave, onClose }: Props) {
  const [type, setType] = useState<string>(lesson?.type ?? "theory");
  const [errors, setErrors] = useState<Errors>({});
  const [message, setMessage] = useState("");
  const [sending, setSending] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (sending) return;
    const problems: Errors = {};
    const draft = readDraft(new FormData(event.currentTarget), problems);
    setErrors(problems);
    setMessage("");
    if (Object.keys(problems).length > 0) return;
    setSending(true);
    try {
      await onSave(draft);
    } catch (error) {
      if (error instanceof ApiError && error.status === 400) setErrors(error.details);
      setMessage(errorText(error));
    } finally {
      setSending(false);
    }
  }

  function field(name: string, label: string, value?: string | number, kind = "text") {
    return <label key={name}>{label}
      <input name={name} defaultValue={value} type={kind} aria-invalid={Boolean(errors[name])} />
      {errors[name] && <small>{errors[name]}</small>}
    </label>;
  }

  return <form onSubmit={submit} noValidate>
    <div className="formTitle">
      <h2 id="form-title">{lesson ? "Изменить занятие" : "Новое занятие"}</h2>
      <button type="button" aria-label="Закрыть" onClick={onClose} disabled={sending}><X /></button>
    </div>
    {field("topic", "Тема занятия", lesson?.topic)}
    <div className="pair">
      <label>Вид занятия
        <select name="type" value={type} onChange={event => setType(event.target.value)}>
          {Object.entries(typeLabels).map(([id, name]) => <option key={id} value={id}>{name}</option>)}
        </select>
      </label>
      {type === "theory" && field("classroom", "Аудитория", lesson?.type === type ? lesson.classroom : undefined, "number")}
      {type === "drive" && field("carBrand", "Марка автомобиля", lesson?.type === type ? lesson.carBrand : undefined)}
      {type === "online" && field("url", "Ссылка на встречу", lesson?.type === type ? lesson.url : undefined, "url")}
    </div>
    <label>Инструктор
      <select name="instructorId" defaultValue={lesson?.instructorId ?? ""}>
        <option value="">Выберите инструктора</option>
        {instructors.map(person => <option key={person.id} value={person.id}>{person.name}</option>)}
      </select>
      {errors.instructorId && <small>{errors.instructorId}</small>}
    </label>
    {field("startsAt", "Дата и время начала", lesson?.startsAt, "datetime-local")}
    <div className="numbers">
      {field("durationMinutes", "Минут", lesson?.durationMinutes, "number")}
      {field("capacity", "Мест", lesson?.capacity, "number")}
      {field("price", "Цена, руб.", lesson?.price, "number")}
    </div>
    {message && <p role="alert">{message}</p>}
    <div className="actions">
      <button type="button" className="outline" onClick={onClose} disabled={sending}>Отмена</button>
      <button className="primary" disabled={sending}>{sending ? "Сохраняем…" : "Сохранить"}</button>
    </div>
  </form>;
}
