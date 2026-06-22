import type { Room } from '../types/game';
import { getPlayerId } from '../utils/playerId';

const BASE = 'http://localhost:8080/api/game';

export const apiService = {
  async createRoom(): Promise<Room> {
    const playerId = getPlayerId();
    const res = await fetch(`${BASE}/create`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        connectionId: '',
        playerId,
      }),
    });
    if (!res.ok) throw new Error('Не удалось создать комнату');
    return res.json();
  },

  async getRoom(url: string): Promise<Room> {
    const res = await fetch(`${BASE}/rooms/${url}`);
    if (!res.ok) throw new Error('Комната не найдена');
    return res.json();
  },
};