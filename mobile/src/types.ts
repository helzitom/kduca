/** Categorías con los mismos valores numéricos que el enum ItemCategory de C#. */
export type ItemCategory = 0 | 1 | 2 | 3;

/** Etiquetas visibles, indexadas por el valor de la categoría. */
export const CATEGORY_LABELS = ['Producto', 'Documento', 'Recibo', 'Otro'] as const;

/** Criterios de orden que acepta la API en el parámetro sort. */
export type SortKey = 'name' | 'soonest' | 'latest';

/** Espacio tal como lo devuelve la API. */
export interface SpaceDto {
  id: string;
  name: string;
  isShared: boolean;
  shareCode: string | null;
}

/** Elemento tal como lo devuelve la API, con los días ya calculados. */
export interface ItemDto {
  id: string;
  name: string;
  category: ItemCategory;
  /** Fecha de vencimiento en formato yyyy-MM-dd. */
  expiresOn: string;
  /** Días restantes. Negativo = días desde que venció. */
  daysRemaining: number;
  isExpired: boolean;
  notifyDaysBefore: number;
}