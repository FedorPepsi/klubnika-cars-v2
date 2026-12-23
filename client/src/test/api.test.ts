import { expect, it, vi } from "vitest";
import { ApiClient, ApiError, errorText } from "../api/ApiClient";

const client = new ApiClient("/api");

it("разбирает GET и передаёт поля в POST и PATCH", async () => {
  const request = vi.fn().mockResolvedValueOnce(Response.json([{ id: "l-1" }]))
    .mockResolvedValueOnce(Response.json({ id: "l-2" }, { status: 201 }))
    .mockResolvedValueOnce(Response.json({ price: 99 }))
    .mockResolvedValueOnce(new Response(null, { status: 204 }));
  vi.stubGlobal("fetch", request);
  expect(await client.get("/lessons")).toEqual([{ id: "l-1" }]);
  await client.create("/lessons", { price: 50 });
  await client.patch("/lessons/l-2", { price: 99 });
  await client.remove("/lessons/l-2");
  expect(request).toHaveBeenCalledWith("/api/lessons", expect.objectContaining({ method: "POST", body: '{"price":50}' }));
  expect(request).toHaveBeenCalledWith("/api/lessons/l-2", expect.objectContaining({ method: "PATCH", body: '{"price":99}' }));
  expect(request).toHaveBeenCalledWith("/api/lessons/l-2", expect.objectContaining({ method: "DELETE" }));
});

it.each([[400, "VALIDATION"], [404, "NOT_FOUND"], [409, "CONFLICT"], [500, "INTERNAL"]])(
  "возвращает ApiError для %i", async (status, code) => {
    const body = { message: "Ошибка", code, details: { topic: "Пусто" } };
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue(Response.json(body, { status })));
    await expect(client.get("/lessons")).rejects.toMatchObject({ ...body, status });
  });

it("даёт понятную ошибку, если прокси вернул пустой ответ", async () => {
  const error = await ApiError.fromResponse(new Response(null, { status: 500 }));
  expect(errorText(error)).toContain("недоступен");
});
