import { Pressable, StyleSheet, Text, View, ViewStyle } from 'react-native';
import { Ionicons } from '@expo/vector-icons';
import { colors, font, radius, shadow, space, tint } from '../theme';

/** Variantes visuales del botón. */
type ButtonVariant = 'primary' | 'secondary' | 'danger';

/** Propiedades del botón principal de la app. */
interface ButtonProps {
  label: string;
  onPress: () => void;
  variant?: ButtonVariant;
  icon?: keyof typeof Ionicons.glyphMap;
  disabled?: boolean;
  style?: ViewStyle;
}

/** Colores de cada variante del botón. */
const PALETTES = {
  primary: { bg: colors.brand[700], fg: colors.white, border: colors.brand[700] },
  secondary: { bg: colors.primarySoft, fg: colors.brand[700], border: colors.border },
  danger: {
    bg: tint(colors.semantic.error, 0.08),
    fg: colors.semantic.error,
    border: tint(colors.semantic.error, 0.2),
  },
} as const;

/**
 * Botón con altura mínima de 44 pt y tres variantes: principal, secundario y peligro.
 * @param props Etiqueta, acción y apariencia del botón.
 */
export function Button({ label, onPress, variant = 'primary', icon, disabled, style }: ButtonProps) {
  const palette = PALETTES[variant];

  return (
    <Pressable
      onPress={onPress}
      disabled={disabled}
      accessibilityRole="button"
      style={({ pressed }) => [
        styles.button,
        { backgroundColor: palette.bg, borderColor: palette.border },
        variant === 'primary' && shadow,
        pressed && styles.pressed,
        disabled && styles.disabled,
        style,
      ]}
    >
      {icon && <Ionicons name={icon} size={18} color={palette.fg} />}
      <Text style={[styles.buttonText, { color: palette.fg }]}>{label}</Text>
    </Pressable>
  );
}

/** Propiedades de un chip seleccionable. */
interface ChipProps {
  label: string;
  active: boolean;
  onPress: () => void;
}

/**
 * Chip seleccionable para orden, categoría y opciones cortas.
 * @param props Etiqueta, estado seleccionado y acción.
 */
export function Chip({ label, active, onPress }: ChipProps) {
  return (
    <Pressable
      onPress={onPress}
      accessibilityRole="button"
      accessibilityState={{ selected: active }}
      style={[styles.chip, active && styles.chipActive]}
    >
      <Text style={[styles.chipText, active && styles.chipTextActive]}>{label}</Text>
    </Pressable>
  );
}

/** Propiedades del estado vacío. */
interface EmptyStateProps {
  onAdd: () => void;
}

/**
 * Estado vacío con guía y una acción clara, en lugar de un texto genérico.
 * @param props Acción para añadir el primer elemento.
 */
export function EmptyState({ onAdd }: EmptyStateProps) {
  return (
    <View style={styles.empty}>
      <View style={styles.emptyIcon}>
        <Ionicons name="leaf-outline" size={36} color={colors.brand[700]} />
      </View>
      <Text style={styles.emptyTitle}>Todo bajo control</Text>
      <Text style={styles.emptyText}>
        Añade productos, documentos o recibos y te avisaremos antes de que venzan.
      </Text>
      <Button label="Añadir el primero" icon="add" onPress={onAdd} />
    </View>
  );
}

const styles = StyleSheet.create({
  button: {
    minHeight: 44,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'center',
    gap: space.sm,
    paddingHorizontal: space.md,
    borderRadius: radius.md,
    borderWidth: 1,
  },
  buttonText: { fontSize: font.size.body, fontWeight: font.weight.bold },
  pressed: { opacity: 0.85, transform: [{ scale: 0.98 }] },
  disabled: { opacity: 0.5 },

  chip: {
    minHeight: 44,
    justifyContent: 'center',
    paddingHorizontal: space.md,
    borderRadius: radius.pill,
    borderWidth: 1,
    borderColor: colors.border,
    backgroundColor: colors.surface,
  },
  chipActive: { backgroundColor: colors.brand[700], borderColor: colors.brand[700] },
  chipText: { fontSize: font.size.body, fontWeight: font.weight.regular, color: colors.textSecondary },
  chipTextActive: { color: colors.white, fontWeight: font.weight.bold },

  empty: {
    alignItems: 'center',
    gap: space.md,
    paddingVertical: space.lg,
    paddingHorizontal: space.lg,
  },
  emptyIcon: {
    width: 80,
    height: 80,
    borderRadius: radius.pill,
    backgroundColor: colors.brand[100],
    alignItems: 'center',
    justifyContent: 'center',
  },
  emptyTitle: { fontSize: font.size.heading, fontWeight: font.weight.bold, color: colors.text },
  emptyText: {
    fontSize: font.size.body,
    color: colors.textSecondary,
    textAlign: 'center',
    lineHeight: 24,
  },
});