import type { ReactNode } from "react";
import { LessonCard } from "./LessonCard";

function LessonList({ children }: { children: ReactNode }) {
  return <section className="catalog" aria-label="Занятия">{children}</section>;
}

LessonList.Row = LessonCard;
LessonList.Empty = function Empty({ children }: { children: ReactNode }) {
  return <div className="empty">{children}</div>;
};

export { LessonList };
