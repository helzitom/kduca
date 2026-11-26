import * as Notifications from 'expo-notifications';
import { Platform } from 'react-native';
import type { ItemDto } from './types';
import Constants, { ExecutionEnvironment } from 'expo-constants';

/** Hora del día (0-23) en la que se muestra el aviso. */
const NOTIFY_HOUR = 9;

/**
 * Reprograma un aviso local por cada elemento próximo a vencer.
 * Es opcional: si el sistema de notificaciones falla, no debe afectar a la lista.
 * @param items Elementos cargados desde la API.
 */
export async function scheduleExpiryReminders(items: ItemDto[]): Promise<void> {
  // En Expo Go los avisos locales no son fiables: se omiten sin error
  if (Constants.executionEnvironment === ExecutionEnvironment.StoreClient) return;

  try {
    // Pide permiso solo si todavía no lo tiene
    const current = await Notifications.getPermissionsAsync();
    let granted = current.status === 'granted';
    if (!granted) {
      const asked = await Notifications.requestPermissionsAsync();
      granted = asked.status === 'granted';
    }
    if (!granted) return;

    // Android necesita un canal para mostrar notificaciones
    if (Platform.OS === 'android') {
      await Notifications.setNotificationChannelAsync('expiry', {
        name: 'Vencimientos',
        importance: Notifications.AndroidImportance.DEFAULT,
      });
    }

    await Notifications.cancelAllScheduledNotificationsAsync();

    const now = new Date();
    for (const item of items) {
      // Día del aviso = vencimiento menos la antelación configurada
      const [y, m, d] = item.expiresOn.split('-').map(Number);
      const fireAt = new Date(y, m - 1, d - item.notifyDaysBefore, NOTIFY_HOUR, 0, 0);

      // No se programan avisos en el pasado
      if (fireAt <= now) continue;

      await Notifications.scheduleNotificationAsync({
        content: {
          title: 'Kduca: próximo a vencer',
          body: `${item.name} vence el ${item.expiresOn}`,
        },
        trigger: {
          type: Notifications.SchedulableTriggerInputTypes.DATE,
          date: fireAt,
          channelId: 'expiry',
        },
      });
    }
  } catch (e) {
    // Los avisos son una mejora: si fallan, solo se registra la advertencia
    console.warn('Avisos locales no disponibles:', e);
  }
}