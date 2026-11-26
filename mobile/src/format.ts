/** Convierte una fecha local a texto yyyy-MM-dd, sin desfase de zona horaria. */
export function toIsoDate(date: Date): string {
  const y = date.getFullYear();
  const m = String(date.getMonth() + 1).padStart(2, '0');
  const d = String(date.getDate()).padStart(2, '0');
  return `${y}-${m}-${d}`;
}

/** Convierte yyyy-MM-dd a Date en hora local. */
export function fromIsoDate(iso: string): Date {
  const [y, m, d] = iso.split('-').map(Number);
  return new Date(y, m - 1, d);
}

/** Muestra yyyy-MM-dd como dd/MM/yyyy. */
export function formatDate(iso: string): string {
  const [y, m, d] = iso.split('-');
  return `${d}/${m}/${y}`;
}

/** Texto del estado: "Faltan X días" o "Venció hace X días". */
export function daysLabel(days: number): string {
  return days >= 0 ? `Faltan ${days} días` : `Venció hace ${-days} días`;
}

/** Fecha de hoy en español, para la cabecera. */
export function todayText(): string {
  return new Date().toLocaleDateString('es-PE', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  });
}