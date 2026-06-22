import { useEffect, useCallback } from 'react';
import { hubService } from '../services/hubService';
import { apiService } from '../services/apiService';
import { useGameStore } from '../stores/gameStore';
import { getPlayerId } from '../utils/playerId';
import type {
    PlayerJoinedEvent,
    MoveMadeEvent,
    GameOverEvent,
    RematchRequestedEvent,
    RematchAcceptedEvent,
    PlayerReconnectedEvent,
    GameStatsEvent,
} from '../types/game';

export function useGame() {
    const store = useGameStore();
    const playerId = getPlayerId();

    useEffect(() => {
        const unsubs = [
            hubService.on<PlayerJoinedEvent>('PlayerJoined', (data) => {
                const isMe = data.connectionId === hubService.connectionId;
                if (isMe) return;

                store.setPlayerJoined({
                    roomId: data.roomId,
                    connectionId: data.connectionId,
                    playerNumber: data.playerNumber,
                    isMe: false,
                });
            }),

            hubService.on<MoveMadeEvent>('MoveMade', (data) => {
                store.setMoveMade(data.row, data.col, data.connectionId);

                if (data.winnerConnectionId) {
                    const isMeWinner = data.winnerConnectionId === hubService.connectionId;
                    const winner = isMeWinner
                        ? store.myPlayerNumber === 1 ? 'X' : 'O'
                        : store.myPlayerNumber === 1 ? 'O' : 'X';
                    store.setGameOver(winner);
                }
            }),

            hubService.on<GameOverEvent>('GameOver', (data) => {
                let winner: 'X' | 'O' | 'draw';
                if (data.isDraw || data.winner === 0) {
                    winner = 'draw';
                } else if (data.winner === 1) {
                    winner = 'X';
                } else {
                    winner = 'O';
                }
                store.setGameOver(winner);
            }),

            hubService.on<RematchRequestedEvent>('RematchRequested', () => {
                store.setRematchRequested(true);
            }),

            hubService.on<RematchAcceptedEvent>('RematchAccepted', () => {
                store.resetBoard();
            }),

            hubService.on<PlayerReconnectedEvent>('PlayerReconnected', (data) => {
                if (data.playerId !== playerId) {
                    store.setError(null);
                }
            }),

            hubService.on<GameStatsEvent>('GameStats', (data) => {
                store.setStats(data.player1Wins, data.player2Wins, data.draws);
            }),
        ];

        return () => unsubs.forEach(fn => fn());
    }, [playerId]);

    const createRoom = useCallback(async () => {
        const room = await apiService.createRoom();
        store.initFromRoom(room, playerId);
        await hubService.invoke('JoinRoomByUrl', room.url, playerId);

        store.setPlayerJoined({
            roomId: room.id,
            connectionId: hubService.connectionId!,
            playerNumber: 1,
            isMe: true,
        });

        return room;
    }, [playerId]);

    const loadRoom = useCallback(async (roomUrl: string) => {
        const room = await apiService.getRoom(roomUrl);
        store.initFromRoom(room, playerId);

        const isPlayer =
            room.firstPlayerId === playerId || room.secondPlayerId === playerId;

        if (isPlayer) {
            await hubService.invoke('ReconnectToRoom', roomUrl, playerId);
        } else {
            await hubService.invoke('JoinRoomByUrl', roomUrl, playerId);

            const isFirstPlayer = !room.firstPlayerId;
            const playerNumber = isFirstPlayer ? 1 : 2;

            store.setPlayerJoined({
                roomId: room.id,
                connectionId: hubService.connectionId!,
                playerNumber: playerNumber as 1 | 2,
                isMe: true,
            });
        }

        return room;
    }, [playerId]);

    const MakeMove = useCallback(async (row: number, col: number) => {
        if (!store.roomId) return;
        try {
            await hubService.invoke('MakeMove', store.roomId, row, col, playerId);
            store.setError(null);
        } catch (err: any) {
            store.setError(err.message || 'Невозможно сделать ход');
        }
    }, [store.roomId, playerId]);

    const requestRematch = useCallback(async () => {
        if (!store.roomId) return;
        await hubService.invoke('RequestRematch', store.roomId, playerId);
    }, [store.roomId, playerId]);

    const acceptRematch = useCallback(async () => {
        if (!store.roomId) return;
        await hubService.invoke('AcceptRematch', store.roomId, playerId);
    }, [store.roomId, playerId]);

    const leaveRoom = useCallback(async () => {
        if (!store.roomUrl) return;
        try {
            await hubService.invoke('LeaveRoom', store.roomUrl, playerId);
        } catch { }
        store.resetAll();
    }, [store.roomUrl, playerId]);

    return {
        roomId: store.roomId,
        roomUrl: store.roomUrl,
        board: store.board,
        currentTurn: store.currentTurn,
        status: store.status,
        winner: store.winner,
        lastMove: store.lastMove,
        error: store.error,
        rematchRequested: store.rematchRequested,
        waitingForOpponent: store.waitingForOpponent,
        playerId,
        isMyTurn: store.currentTurn === store.myPlayerNumber,
        mySymbol: store.myPlayerNumber === 1 ? 'X' : 'O',
        stats: store.stats,

        createRoom,
        loadRoom,
        MakeMove,
        requestRematch,
        acceptRematch,
        leaveRoom,
        setError: store.setError,
    };
}