import { useState, useEffect } from "react";
import { ApiClient } from "./ApiClient";

const files = new ApiClient("");

// Отдельный режим ЛР 3.4-3.5. В итоговом каталоге данные запрашивает SchoolStore.
export function useFetch<T>(path: string) {
  const [data, setData] = useState<T | null>(null);
  const [error, setError] = useState("");
  const [attempt, setAttempt] = useState(0);

  useEffect(() => {
    const controller = new AbortController();
    files.get<T>(path, controller.signal)
      .then(result => { if (!controller.signal.aborted) setData(result); })
      .catch(() => {
        if (!controller.signal.aborted) setError("Не удалось прочитать " + path + ". Проверьте файл.");
      });
    return () => controller.abort();
  }, [path, attempt]);

  function retry() {
    setError("");
    setData(null);
    setAttempt(value => value + 1);
  }

  return { data, error, retry };
}
