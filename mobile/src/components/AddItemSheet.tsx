import { useEffect, useState } from 'react';
import { Alert, Modal, Platform, Pressable, StyleSheet, Text, TextInput, View } from 'react-native';
import DateTimePicker, { DateTimePickerEvent } from '@react-native-community/datetimepicker';
import { Ionicons } from '@expo/vector-icons';
import { formatDate, toIsoDate } from '../format';
import { CATEGORY_LABELS, ItemCategory } from '../types';
import { colors, font, radius, space } from '../theme';
import { Button, Chip } from './ui';

/** Datos que el formulario entrega al guardar. */
export interface NewItemInput {
  name: string;
  category: ItemCategory;
  expiresOn: Date;
  notifyDaysBefore: number;
}

/** Propiedades de la hoja de alta. */
interface AddItemSheetProps {
  visible: boolean;
  onClose: () => void;
  onSave: (input: NewItemInput) => Promise<void>;
}

/** Máximo de días de antelación para avisar. */
const MAX_NOTIFY_DAYS = 30;

/**
 * Hoja inferior para añadir un elemento. Se abre desde el botón flotante,
 * dentro de la zona del pulgar.
 * @param props Visibilidad, cierre y acción de guardado.
 */
export function AddItemSheet({ visible, onClose, onSave }: AddItemSheetProps) {
  /** Nombre del elemento. */
  const [name, setName] = useState('');
  /** Categoría seleccionada. */
  const [category, setCategory] = useState<ItemCategory>(0);
  /** Fecha de vencimiento elegida. */
  const [expiresOn, setExpiresOn] = useState(new Date());
  /** Días de antelación para avisar. */
  const [notifyDays, setNotifyDays] = useState(2);
  /** Indica si el selector de fecha está visible. */
  const [showDate, setShowDate] = useState(false);
  /** Evita guardar dos veces mientras se envía. */
  const [saving, setSaving] = useState(false);

  // Cada vez que se abre, el formulario empieza limpio
  useEffect(() => {
    if (visible) {
      setName('');
      setCategory(0);
      setExpiresOn(new Date());
      setNotifyDays(2);
      setShowDate(false);
    }
  }, [visible]);

  /**
   * Recibe la fecha del selector. En Android el selector se cierra solo.
   * @param event Evento del selector.
   * @param selected Fecha elegida.
   */
  function handleDateChange(event: DateTimePickerEvent, selected?: Date) {
    if (Platform.OS === 'android') setShowDate(false);
    if (event.type === 'set' && selected) setExpiresOn(selected);
  }

  /** Valida el nombre y envía el elemento. */
  async function handleSave() {
    if (!name.trim()) {
      Alert.alert('Falta el nombre', 'Escribe un nombre para el elemento.');
      return;
    }
    setSaving(true);
    try {
      await onSave({ name: name.trim(), category, expiresOn, notifyDaysBefore: notifyDays });
    } finally {
      setSaving(false);
    }
  }

  return (
    <Modal visible={visible} transparent animationType="slide" onRequestClose={onClose}>
      <View style={styles.overlay}>
        <Pressable style={StyleSheet.absoluteFill} onPress={onClose} accessibilityLabel="Cerrar" />

        <View style={styles.sheet}>
          <View style={styles.handle} />
          <Text style={styles.title}>Nuevo elemento</Text>

          <Text style={styles.label}>Nombre</Text>
          <TextInput
            style={styles.input}
            placeholder="Ej. Leche entera"
            placeholderTextColor={colors.textMuted}
            value={name}
            onChangeText={setName}
          />

          <Text style={styles.label}>Tipo</Text>
          <View style={styles.row}>
            {CATEGORY_LABELS.map((label, i) => (
              <Chip
                key={label}
                label={label}
                active={category === i}
                onPress={() => setCategory(i as ItemCategory)}
              />
            ))}
          </View>

          <Text style={styles.label}>Vence</Text>
          <Pressable style={styles.dateRow} onPress={() => setShowDate(true)} accessibilityRole="button">
            <Ionicons name="calendar-outline" size={20} color={colors.brand[600]} />
            <Text style={styles.dateText}>{formatDate(toIsoDate(expiresOn))}</Text>
          </Pressable>

          {showDate && (
            <DateTimePicker
              value={expiresOn}
              mode="date"
              display={Platform.OS === 'ios' ? 'spinner' : 'default'}
              onChange={handleDateChange}
            />
          )}
          {showDate && Platform.OS === 'ios' && (
            <Button label="Listo" variant="secondary" onPress={() => setShowDate(false)} />
          )}

          <Text style={styles.label}>Avisar antes (días)</Text>
          <View style={styles.stepper}>
            <Pressable
              style={styles.stepBtn}
              onPress={() => setNotifyDays((d) => Math.max(0, d - 1))}
              accessibilityLabel="Quitar un día"
            >
              <Ionicons name="remove" size={20} color={colors.brand[700]} />
            </Pressable>
            <Text style={styles.stepValue}>{notifyDays}</Text>
            <Pressable
              style={styles.stepBtn}
              onPress={() => setNotifyDays((d) => Math.min(MAX_NOTIFY_DAYS, d + 1))}
              accessibilityLabel="Añadir un día"
            >
              <Ionicons name="add" size={20} color={colors.brand[700]} />
            </Pressable>
          </View>

          <View style={styles.footer}>
            <Button label="Cancelar" variant="secondary" onPress={onClose} style={styles.flex} />
            <Button
              label={saving ? 'Guardando…' : 'Guardar'}
              onPress={handleSave}
              disabled={saving}
              style={styles.flex}
            />
          </View>
        </View>
      </View>
    </Modal>
  );
}

const styles = StyleSheet.create({
  overlay: { flex: 1, justifyContent: 'flex-end', backgroundColor: 'rgba(20, 41, 31, 0.4)' },
  sheet: {
    backgroundColor: colors.surface,
    borderTopLeftRadius: radius.lg,
    borderTopRightRadius: radius.lg,
    padding: space.lg,
    paddingBottom: space.xl,
    gap: space.sm,
  },
  handle: {
    alignSelf: 'center',
    width: 40,
    height: 4,
    borderRadius: radius.pill,
    backgroundColor: colors.brand[100],
    marginBottom: space.sm,
  },
  title: { fontSize: font.size.heading, fontWeight: font.weight.bold, color: colors.text },
  label: {
    fontSize: font.size.caption,
    fontWeight: font.weight.bold,
    color: colors.textSecondary,
    marginTop: space.xs,
  },
  input: {
    minHeight: 44,
    borderRadius: radius.md,
    borderWidth: 1,
    borderColor: colors.border,
    backgroundColor: colors.background,
    paddingHorizontal: space.md,
    fontSize: font.size.body,
    color: colors.text,
  },
  row: { flexDirection: 'row', flexWrap: 'wrap', gap: space.sm },
  dateRow: {
    minHeight: 44,
    flexDirection: 'row',
    alignItems: 'center',
    gap: space.sm,
    borderRadius: radius.md,
    borderWidth: 1,
    borderColor: colors.border,
    backgroundColor: colors.background,
    paddingHorizontal: space.md,
  },
  dateText: { fontSize: font.size.body, fontWeight: font.weight.bold, color: colors.text },
  stepper: { flexDirection: 'row', alignItems: 'center', gap: space.md },
  stepBtn: {
    width: 44,
    height: 44,
    borderRadius: radius.pill,
    alignItems: 'center',
    justifyContent: 'center',
    backgroundColor: colors.primarySoft,
    borderWidth: 1,
    borderColor: colors.border,
  },
  stepValue: {
    minWidth: 32,
    textAlign: 'center',
    fontSize: font.size.heading,
    fontWeight: font.weight.bold,
    color: colors.text,
    fontVariant: ['tabular-nums'],
  },
  footer: { flexDirection: 'row', gap: space.sm, marginTop: space.md },
  flex: { flex: 1 },
});