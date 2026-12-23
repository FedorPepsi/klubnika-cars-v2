export class ApiError extends Error {
  readonly status: number;
  readonly code: string;
  readonly details: Record<string, string>;

  constructor(status: number, code: string, message: string, details: Record<string, string> = {}) {
    super(message);
    this.status = status;
    this.code = code;
    this.details = details;
  }

  static async fromResponse(response: Response) {
    const { status } = response;
    const body = await response.json().catch(() => null);
    if (!body?.code || !body?.message) {
      if (status === 413) return new ApiError(status, "TOO_LARGE", "Слишком много текста. Сократите поля формы.");
      if (status === 429) return new ApiError(status, "BUSY", "Слишком много запросов. Повторите через несколько секунд.");
      if (status >= 500) return new ApiError(status, "OFFLINE", "Сервер недоступен. Проверьте запуск API.");
      return new ApiError(status, "UNKNOWN", "Ошибка HTTP " + status);
    }
    return new ApiError(status, body.code, body.message, body.details);
  }
}

export function errorText(error: unknown): string {
  if (error instanceof ApiError) {
    if (error.status === 404) return "Данные устарели. " + error.message;
    if (error.status === 409) return "Конфликт. " + error.message;
    if (error.status >= 500) return "Ошибка сервера. " + error.message;
    return error.message;
  }
  return "Нет связи с сервером. Проверьте подключение и повторите запрос.";
}

export class ApiClient {
  readonly #base: string;
  constructor(base: string) { this.#base = base; }

  async #request(method: string, path: string, data?: unknown, signal?: AbortSignal) {
    const response = await fetch(this.#base + path, {
      method, signal,
      body: data === undefined ? undefined : JSON.stringify(data),
      headers: data === undefined ? {} : { "Content-Type": "application/json" },
    });
    if (!response.ok) throw await ApiError.fromResponse(response);
    return response;
  }

  async get<T>(path: string, signal?: AbortSignal): Promise<T> {
    return (await this.#request("GET", path, undefined, signal)).json();
  }

  async create<T>(path: string, data?: unknown): Promise<T> {
    return (await this.#request("POST", path, data)).json();
  }

  async patch<T>(path: string, changes: unknown): Promise<T> {
    return (await this.#request("PATCH", path, changes)).json();
  }

  async remove(path: string): Promise<void> {
    await this.#request("DELETE", path);
  }
}

export const api = new ApiClient("/api");
