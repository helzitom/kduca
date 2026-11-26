import { Pressable, StyleSheet, Text, View } from 'react-native';
import { Ionicons } from '@expo/vector-icons';
import { formatDate } from '../format';
import { CATEGORY_LABELS, ItemDto } from '../types';
import { colors, font, radius, shadow, space, tint } from '../theme';

/** Propiedades de la tarjeta de un elemento. */
interface ItemCardProps {
  item: ItemDto;
  onRenew: () => void;
  onDelete: () => void;
}

/**
 * Devuelve el color de estado según la urgencia del elemento.
 * @param item Elemento con sus días calculados.
 * @returns Rojo si venció, amarillo si está dentro de la ventana de aviso, verde si está vigente.
 */
function statusColor(item: ItemDto): string {
  if (item.isExpired) return colors.semantic.error;
  if (item.daysRemaining <= item.notifyDaysBefore) return colors.semantic.warning;
  return colors.semantic.success;
}

/**
 * Texto que acompaña al número de días.
 * @param days Días restantes. Negativo = días desde que venció.
 * @returns Frase corta que describe el número.
 */
function countCaption(days: number): string {
  if (days > 0) return 'días restantes';
  if (days === 0) return 'vence hoy';
  return 'días desde que venció';
}

/**
 * Tarjeta de un elemento: el número de días es lo primero que se lee.
 * @param props Elemento y acciones de renovar y eliminar.
 */
export function ItemCard({ item, onRenew, onDelete }: ItemCardProps) {
  const color = statusColor(item);

  return (
    <View style={styles.shadowWrap}>
      <View style={styles.card}>
        <View style={[styles.stripe, { backgroundColor: color }]} />

        <View style={styles.body}>
          <View style={styles.topRow}>
            <View style={styles.badge}>
              <Text style={styles.badgeText}>{CATEGORY_LABELS[item.category]}</Text>
            </View>
            <Text style={styles.date}>{formatDate(item.expiresOn)}</Text>
          </View>

          <Text style={styles.name} numberOfLines={2}>
            {item.name}
          </Text>

          <View style={styles.footer}>
            <View>
              <Text style={[styles.count, { color }]}>{Math.abs(item.daysRemaining)}</Text>
              <Text style={styles.countCaption}>{countCaption(item.daysRemaining)}</Text>
            </View>

            <View style={styles.actions}>
              <IconAction icon="refresh-outline" label="Renovar fecha" color={colors.brand[600]} onPress={onRenew} />
              <IconAction icon="trash-outline" label="Eliminar" color={colors.semantic.error} onPress={onDelete} />
            </View>
          </View>
        </View>
      </View>
    </View>
  );
}

/** Propiedades de un botón de icono. */
interface IconActionProps {
  icon: keyof typeof Ionicons.glyphMap;
  label: string;
  color: string;
  onPress: () => void;
}

/**
 * Botón de icono de 44 pt con etiqueta de accesibilidad.
 * @param props Icono, etiqueta accesible, color y acción.
 */
function IconAction({ icon, label, color, onPress }: IconActionProps) {
  return (
    <Pressable
      onPress={onPress}
      accessibilityLabel={label}
      accessibilityRole="button"
      style={({ pressed }) => [styles.iconAction, pressed && { opacity: 0.7 }]}
    >
      <Ionicons name={icon} size={20} color={color} />
    </Pressable>
  );
}

const styles = StyleSheet.create({
  shadowWrap: { borderRadius: radius.lg, ...shadow },
  card: {
    flexDirection: 'row',
    backgroundColor: colors.surface,
    borderRadius: radius.lg,
    borderWidth: 1,
    borderColor: colors.border,
    overflow: 'hidden',
  },
  stripe: { width: 4 },
  body: { flex: 1, padding: space.md, gap: space.sm },

  topRow: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center' },
  badge: {
    paddingHorizontal: space.sm,
    paddingVertical: space.xs,
    borderRadius: radius.pill,
    backgroundColor: tint(colors.semantic.info, 0.12),
  },
  badgeText: {
    fontSize: font.size.caption,
    fontWeight: font.weight.bold,
    color: colors.semantic.info,
  },
  date: { fontSize: font.size.caption, color: colors.textMuted },

  name: { fontSize: font.size.body, fontWeight: font.weight.bold, color: colors.text },

  footer: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'flex-end',
    marginTop: space.xs,
  },
  count: {
    fontSize: font.size.heading,
    fontWeight: font.weight.bold,
    fontVariant: ['tabular-nums'],
  },
  countCaption: { fontSize: font.size.caption, color: colors.textSecondary },

  actions: { flexDirection: 'row', gap: space.sm },
  iconAction: {
    width: 44,
    height: 44,
    borderRadius: radius.pill,
    alignItems: 'center',
    justifyContent: 'center',
    backgroundColor: colors.primarySoft,
    borderWidth: 1,
    borderColor: colors.border,
  },
});