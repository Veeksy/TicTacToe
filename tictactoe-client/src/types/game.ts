// ==================== REST API ====================

export interface Room {
  id: number;
  url: string;
  currentPlayerStep: number;        // 0 = None, 1 = Player1, 2 = Player2
  firstPlayerId: string | null;
  secondPlayerId: string | null;
  firstPlayerConnectionId: string;
  secondPlayerConnectionId: string;
  gameArea: number[];               // int[9]: 0 = пусто, 1 = X, 2 = O
}

// ==================== События SignalR ====================

export interface PlayerJoinedEvent {
  roomId: number;
  connectionId: string;
  playerNumber: 1 | 2;
}

export interface MoveMadeEvent {
  roomId: number;
  connectionId: string;
  row: number;
  col: number;
  winnerConnectionId: string | null;
}

export interface GameOverEvent {
  roomId: number;
  winner: number | null;
  isDraw: boolean;
}

export interface GameStatsEvent {
    player1Wins: number;
    player2Wins: number;
    draws: number;
}

export interface RematchRequestedEvent {
  roomId: number;
  playerId: string;
}

export interface RematchAcceptedEvent {
  roomId: number;
}

export interface PlayerReconnectedEvent {
  roomId: number;
  playerId: string;
  connectionId: string;
}

// ==================== Внутренние типы ====================

export type CellValue = 'X' | 'O' | null;
export type Board = CellValue[][];
export type GameStatus = 'waiting' | 'playing' | 'finished';
export type Winner = 'X' | 'O' | 'draw' | null;