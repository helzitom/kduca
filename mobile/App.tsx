import { useCallback, useEffect, useState } from 'react';
import {
  ActivityIndicator, Alert, FlatList, Modal, Platform, Pressable, SafeAreaView,
  Share, StyleSheet, Text, TextInput, View,
} from 'react-native';
import DateTimePicker, { DateTimePickerEvent } from '@react-native-community/datetimepicker';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { Ionicons } from '@expo/vector-icons';
import * as api from './src/api';
import { API_URL } from './src/config';
import { ItemDto, SortKey } from './src/types';
import { fromIsoDate, todayText, toIsoDate } from './src/format';
import { scheduleExpiryReminders } from './src/notifications';
import { colors, font, radius, shadow, space } from './src/theme';
import { Button, Chip, EmptyState } from './src/components/ui';
import { ItemCard } from './src/components/ItemCard';
import { AddItemSheet, NewItemInput } from './src/components/AddItemSheet';

/** Clave con la que se guarda el id del espacio activo en el teléfono. */
const SPACE_KEY = 'kduca.spaceId';

/** Opciones de orden que se muestran como chips. */
const SORTS: { key: SortKey; label: string }[] = [
  { key: 'soonest', label: 'Próximos' },
  { key: 'latest', label: 'Lejanos' },
  { key: 'name', label: 'Nombre' },
];

/** Pantalla principal de Kduca: lista, orden, alta, renovación, borrado y espacios compartidos. */
export default function App() {
  /** Id del espacio activo. Es null mientras la app se conecta. */
  const [spaceId, setSpaceId] = useState<string | null>(null);
  /** Mensaje de error si no se puede conectar con la API. */
  const [connectionError, setConnectionError] = useState<string | null>(null);
  /** Criterio de orden actual. */
  const [sort, setSort] = useState<SortKey>('soonest');
  /** Elementos ya ordenados por la API. */
  const [items, setItems] = useState<ItemDto[]>([]);
  /** Indica si se están cargando los elementos. */
  const [loading, setLoading] = useState(false);
  /** Indica si la hoja de alta está abierta. */
  const [sheetOpen, setSheetOpen] = useState(false);
  /** Elemento que se está renovando, o null. */
  const [renewTarget, setRenewTarget] = useState<ItemDto | null>(null);
  /** Fecha temporal elegida al renovar (en iOS se confirma con un botón). */
  const [renewDate, setRenewDate] = useState(new Date());
  /** Código de un espacio compartido al que el usuario quiere unirse. */
  const [joinCode, setJoinCode] = useState('');

  /**
   * Obtiene el espacio guardado o crea uno privado la primera vez.
   * Si la API no responde, guarda el error para mostrarlo con un botón de reintento.
   */
  const bootstrap = useCallback(async () => {
    setConnectionError(null);
    try {
      let id = await AsyncStorage.getItem(SPACE_KEY);
      if (!id) {
        const space = await api.createSpace('Mi casa', false);
        id = space.id;
        await AsyncStorage.setItem(SPACE_KEY, id);
      }
      setSpaceId(id);
    } catch (e) {
      setConnectionError(`No se pudo conectar con:\n${API_URL}\n\n${String(e)}`);
    }
  }, []);

  // Al abrir la app, intenta conectar
  useEffect(() => {
    bootstrap();
  }, [bootstrap]);

  /** Descarga los elementos con el orden actual y reprograma los avisos. */
  const loadItems = useCallback(async () => {
    if (!spaceId) return;
    setLoading(true);
    try {
      const list = await api.getItems(spaceId, sort);
      setItems(list);
      await scheduleExpiryReminders(list);
    } catch (e) {
      Alert.alert('Error al cargar', String(e));
    } finally {
      setLoading(false);
    }
  }, [spaceId, sort]);

  // Recarga cuando cambia el espacio o el orden
  useEffect(() => {
    loadItems();
  }, [loadItems]);

  /**
   * Guarda un elemento nuevo y cierra la hoja si todo sale bien.
   * @param input Datos del formulario.
   */
  async function handleAdd(input: NewItemInput) {
    try {
      await api.addItem(spaceId!, {
        name: input.name,
        category: input.category,
        expiresOn: toIsoDate(input.expiresOn),
        notifyDaysBefore: input.notifyDaysBefore,
      });
      setSheetOpen(false);
      await loadItems();
    } catch (e) {
      Alert.alert('No se pudo guardar', String(e));
    }
  }

  /**
   * Abre el selector de fecha para renovar un elemento.
   * @param item Elemento a renovar.
   */
  function openRenew(item: ItemDto) {
    setRenewDate(fromIsoDate(item.expiresOn));
    setRenewTarget(item);
  }

  /**
   * Guarda la nueva fecha de vencimiento y recarga la lista.
   * @param item Elemento a renovar.
   * @param date Nueva fecha de vencimiento.
   */
  async function saveRenew(item: ItemDto, date: Date) {
    setRenewTarget(null);
    try {
      await api.renewItem(item.id, toIsoDate(date));
      await loadItems();
    } catch (e) {
      Alert.alert('Error', String(e));
    }
  }

  /**
   * Recibe la fecha del selector nativo de Android, que se cierra solo.
   * @param event Evento del selector.
   * @param selected Fecha elegida.
   */
  function onAndroidRenewChange(event: DateTimePickerEvent, selected?: Date) {
    const target = renewTarget;
    setRenewTarget(null);
    if (event.type === 'set' && selected && target) saveRenew(target, selected);
  }

  /**
   * Pide confirmación y elimina un elemento.
   * @param item Elemento a eliminar.
   */
  function handleDelete(item: ItemDto) {
    Alert.alert('Eliminar elemento', `¿Eliminar "${item.name}"?`, [
      { text: 'Cancelar', style: 'cancel' },
      {
        text: 'Eliminar',
        style: 'destructive',
        onPress: async () => {
          try {
            await api.deleteItem(item.id);
            await loadItems();
          } catch (e) {
            Alert.alert('Error', String(e));
          }
        },
      },
    ]);
  }

  /** Genera el código del espacio y lo comparte con el menú nativo del teléfono. */
  async function handleShare() {
    try {
      const space = await api.enableSharing(spaceId!);
      await Share.share({
        message: `Únete a mi espacio en Kduca con el código ${space.shareCode}`,
      });
    } catch (e) {
      Alert.alert('Error', String(e));
    }
  }

  /** Une el teléfono a un espacio compartido y cambia a él. */
  async function handleJoin() {
    try {
      const space = await api.joinSpace(joinCode.trim().toUpperCase());
      await AsyncStorage.setItem(SPACE_KEY, space.id);
      setSpaceId(space.id);
      setJoinCode('');
      Alert.alert('Listo', `Ahora estás en "${space.name}"`);
    } catch {
      Alert.alert('Código no válido', 'Revisa el código e inténtalo de nuevo.');
    }
  }

  /** Cabecera: fecha, orden, espacio compartido y unirse. */
  const header = (
    <View style={styles.header}>
      <View style={styles.hero}>
        <View style={{ flex: 1 }}>
          <Text style={styles.title}>Kduca</Text>
          <Text style={styles.today}>{todayText()}</Text>
        </View>
        <Ionicons name="leaf" size={32} color={colors.brand[600]} />
      </View>

      <View style={styles.row}>
        {SORTS.map((s) => (
          <Chip key={s.key} label={s.label} active={sort === s.key} onPress={() => setSort(s.key)} />
        ))}
      </View>

      <View style={styles.spaceCard}>
        <Text style={styles.sectionTitle}>Espacio compartido</Text>
        <Text style={styles.sectionText}>
          Comparte tu lista con tu familia o únete con un código.
        </Text>
        <Button label="Compartir código" icon="share-social-outline" variant="secondary" onPress={handleShare} />

        <View style={styles.joinRow}>
          <TextInput
            style={styles.input}
            placeholder="KD-XXXXXX"
            placeholderTextColor={colors.textMuted}
            autoCapitalize="characters"
            value={joinCode}
            onChangeText={setJoinCode}
          />
          <Button label="Unirse" onPress={handleJoin} />
        </View>
      </View>
    </View>
  );

  // Sin espacio todavía: muestra el error con reintento, o el spinner mientras conecta
  if (!spaceId) {
    return (
      <SafeAreaView style={styles.center}>
        {connectionError ? (
          <View style={styles.errorBox}>
            <Text style={styles.sectionTitle}>Sin conexión</Text>
            <Text style={styles.sectionText}>{connectionError}</Text>
            <Button label="Reintentar" onPress={bootstrap} />
          </View>
        ) : (
          <ActivityIndicator color={colors.brand[600]} />
        )}
      </SafeAreaView>
    );
  }

  return (
    <SafeAreaView style={styles.container}>
      <FlatList
        data={items}
        keyExtractor={(i) => i.id}
        renderItem={({ item }) => (
          <ItemCard item={item} onRenew={() => openRenew(item)} onDelete={() => handleDelete(item)} />
        )}
        ListHeaderComponent={header}
        ListEmptyComponent={
          loading ? <ActivityIndicator color={colors.brand[600]} /> : <EmptyState onAdd={() => setSheetOpen(true)} />
        }
        contentContainerStyle={styles.list}
        ItemSeparatorComponent={() => <View style={{ height: space.md }} />}
      />

      {/* Botón flotante en la zona del pulgar */}
      <Pressable
        onPress={() => setSheetOpen(true)}
        accessibilityLabel="Añadir elemento"
        accessibilityRole="button"
        style={({ pressed }) => [styles.fab, shadow, pressed && { opacity: 0.85 }]}
      >
        <Ionicons name="add" size={28} color={colors.white} />
      </Pressable>

      <AddItemSheet visible={sheetOpen} onClose={() => setSheetOpen(false)} onSave={handleAdd} />

      {/* Selector de renovación: nativo en Android, hoja propia en iOS */}
      {renewTarget && Platform.OS === 'android' && (
        <DateTimePicker value={renewDate} mode="date" onChange={onAndroidRenewChange} />
      )}
      {renewTarget && Platform.OS === 'ios' && (
        <Modal transparent animationType="slide" onRequestClose={() => setRenewTarget(null)}>
          <View style={styles.overlay}>
            <View style={styles.sheet}>
              <Text style={styles.sectionTitle}>Nueva fecha de vencimiento</Text>
              <DateTimePicker
                value={renewDate}
                mode="date"
                display="spinner"
                onChange={(_, d) => d && setRenewDate(d)}
              />
              <Button label="Guardar fecha" onPress={() => saveRenew(renewTarget, renewDate)} />
              <Button label="Cancelar" variant="secondary" onPress={() => setRenewTarget(null)} />
            </View>
          </View>
        </Modal>
      )}
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: colors.background },
  center: { flex: 1, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.background },
  errorBox: { gap: space.md, padding: space.lg, width: '100%' },
  list: { padding: space.md, paddingBottom: 96 },
  header: { gap: space.md, marginBottom: space.md },

  hero: { flexDirection: 'row', alignItems: 'center', paddingTop: space.sm },
  title: { fontSize: font.size.title, fontWeight: font.weight.bold, color: colors.brand[700] },
  today: {
    fontSize: font.size.caption,
    color: colors.textSecondary,
    textTransform: 'capitalize',
    marginTop: space.xs,
  },
  row: { flexDirection: 'row', flexWrap: 'wrap', gap: space.sm },

  spaceCard: {
    gap: space.sm,
    padding: space.md,
    borderRadius: radius.lg,
    borderWidth: 1,
    borderColor: colors.border,
    backgroundColor: colors.surface,
    ...shadow,
  },
  sectionTitle: { fontSize: font.size.body, fontWeight: font.weight.bold, color: colors.text },
  sectionText: { fontSize: font.size.caption, color: colors.textSecondary },
  joinRow: { flexDirection: 'row', gap: space.sm, alignItems: 'center' },
  input: {
    flex: 1,
    minHeight: 44,
    borderRadius: radius.md,
    borderWidth: 1,
    borderColor: colors.border,
    backgroundColor: colors.background,
    paddingHorizontal: space.md,
    fontSize: font.size.body,
    color: colors.text,
  },

  fab: {
    position: 'absolute',
    right: space.lg,
    bottom: space.xl,
    width: 56,
    height: 56,
    borderRadius: radius.pill,
    backgroundColor: colors.brand[700],
    alignItems: 'center',
    justifyContent: 'center',
  },

  overlay: { flex: 1, justifyContent: 'flex-end', backgroundColor: 'rgba(20, 41, 31, 0.4)' },
  sheet: {
    backgroundColor: colors.surface,
    borderTopLeftRadius: radius.lg,
    borderTopRightRadius: radius.lg,
    padding: space.lg,
    paddingBottom: space.xl,
    gap: space.sm,
  },
});