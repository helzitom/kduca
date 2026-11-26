import { API_URL } from './config';
import type { ItemCategory, ItemDto, SortKey, SpaceDto } from './types';

/**
 * Envía una petición JSON a la API y devuelve la respuesta tipada.
 * Lanza un error si el servidor responde con código de error.
 * @param path Ruta relativa dentro de /api.
 * @param method Método HTTP.
 * @param body Cuerpo opcional que se envía como JSON.
 */
async function request<T>(path: string, method: string, body?: unknown): Promise<T> {
  // Corta la petición si la API no responde en 8 segundos
  const controller = new AbortController();
  const timer = setTimeout(() => controller.abort(), 8000);

  try {
    const res = await fetch(`${API_URL}/api${path}`, {
      method,
      headers: { 'Content-Type': 'application/json' },
      body: body ? JSON.stringify(body) : undefined,
      signal: controller.signal,
    });

    if (!res.ok) throw new Error(`Error ${res.status}`);

    // 204 No Content no tiene cuerpo
    if (res.status === 204) return undefined as T;
    return (await res.json()) as T;
  } finally {
    clearTimeout(timer);
  }
}

/** Crea un espacio privado o compartido. */
export const createSpace = (name: string, isShared: boolean) =>
  request<SpaceDto>('/spaces', 'POST', { name, isShared });

/** Se une a un espacio compartido con su código. */
export const joinSpace = (code: string) =>
  request<SpaceDto>('/spaces/join', 'POST', { code });

/** Activa el compartir y genera un código para el espacio. */
export const enableSharing = (spaceId: string) =>
  request<SpaceDto>(`/spaces/${spaceId}/share`, 'POST');

/** Obtiene los elementos del espacio con el orden indicado. */
export const getItems = (spaceId: string, sort: SortKey) =>
  request<ItemDto[]>(`/spaces/${spaceId}/items?sort=${sort}`, 'GET');

/** Añade un elemento al espacio. */
export const addItem = (
  spaceId: string,
  body: { name: string; category: ItemCategory; expiresOn: string; notifyDaysBefore: number },
) => request<ItemDto>(`/spaces/${spaceId}/items`, 'POST', body);

/** Reinicia la fecha de vencimiento de un elemento. */
export const renewItem = (itemId: string, newExpiresOn: string) =>
  request<void>(`/items/${itemId}/renew`, 'PUT', { newExpiresOn });

/** Elimina un elemento. */
export const deleteItem = (itemId: string) =>
  request<void>(`/items/${itemId}`, 'DELETE');

