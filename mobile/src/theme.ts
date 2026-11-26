import { Platform, ViewStyle } from 'react-native';
/** Paleta de marca, de más oscuro (700) a más claro (100). */
const brand = {
  700: '#2D6A4F',
  600: '#40916C',
  500: '#52B788',
  400: '#74C69D',
  100: '#B7E4C7',
} as const;

/** Colores semánticos para estados y mensajes. */
const semantic = {
  success: '#10B981',
  error: '#EF4444',
  warning: '#F59E0B',
  info: '#3B82F6',
} as const;

/** Colores del sistema: 60 % fondo, 30 % texto oscuro, 10 % acento. */
export const colors = {
  brand,
  semantic,
  /** 60 %: fondo neutro suave con tinte verde. */
  background: '#F6FAF8',
  surface: '#FFFFFF',
  white: '#FFFFFF',
  /** 30 %: texto principal. */
  text: '#14291F',
  /** Texto secundario: 70 % de opacidad del texto principal. */
  textSecondary: 'rgba(20, 41, 31, 0.7)',
  /** Texto de apoyo: 55 % de opacidad. */
  textMuted: 'rgba(20, 41, 31, 0.55)',
  /** Bordes sutiles del color primario al 12 %. */
  border: 'rgba(45, 106, 79, 0.12)',
  /** Fondo de botones secundarios: color primario al 5 %. */
  primarySoft: 'rgba(45, 106, 79, 0.05)',
} as const;

/**
 * Añade transparencia a un color hexadecimal de 6 dígitos.
 * @param hex Color en formato #RRGGBB.
 * @param alpha Opacidad entre 0 y 1.
 * @returns Color en formato #RRGGBBAA.
 */
export const tint = (hex: string, alpha: number): string =>
  hex + Math.round(alpha * 255).toString(16).padStart(2, '0');

/** Escala de espaciado basada en una cuadrícula de 4 y 8 puntos. */
export const space = { xs: 4, sm: 8, md: 16, lg: 24, xl: 32 } as const;

/** Radios de borde para tarjetas, controles y elementos circulares. */
export const radius = { sm: 8, md: 16, lg: 24, pill: 999 } as const;

/** Tipografía: 4 tamaños y 2 pesos, como marca la guía. */
export const font = {
  size: { caption: 12, body: 16, heading: 20, title: 28 },
  weight: { regular: '400', bold: '700' },
} as const;

/** Sombra suave tintada con el verde de marca, nunca gris puro. */
export const shadow: ViewStyle =
  Platform.OS === 'ios'
    ? {
        shadowColor: brand[700],
        shadowOpacity: 0.12,
        shadowRadius: 12,
        shadowOffset: { width: 0, height: 4 },
      }
    : { elevation: 3 };