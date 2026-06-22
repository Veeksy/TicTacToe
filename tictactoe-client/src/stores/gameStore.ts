import { create } from 'zustand';
import type { Board, GameStatus, Winner, Room } from '../types/game';
import { hubService } from '../services/hubService';

const EMPTY_BOARD: Board = [
    [null, null, null],
    [null, null, null],
    [null, null, null],
];

interface GameState {
    roomId: number | null;
    roomUrl: string | null;
    myPlayerNumber: 1 | 2 | null;
    myConnectionId: string | null;
    opponentConnectionId: string | null;
    board: Board;
    currentTurn: 1 | 2;
    status: GameStatus;
    winner: Winner;
    lastMove: { row: number; col: number } | null;
    error: string | null;
    rematchRequested: boolean;
    waitingForOpponent: boolean;
    initialLoad: boolean;
    stats: { player1Wins: number; player2Wins: number; draws: number } | null;

    setRoom: (roomId: number, roomUrl: string) => void;
    setPlayerJoined: (data: { roomId: number; connectionId: string; playerNumber: 1 | 2; isMe: boolean }) => void;
    setMoveMade: (row: number, col: number, connectionId: string) => void;
    setGameOver: (winner: Winner) => void;
    setRematchRequested: (requested: boolean) => void;
    resetBoard: () => void;
    resetAll: () => void;
    initFromRoom: (room: Room, myPlayerId: string) => void;
    setError: (error: string | null) => void;
    setStats: (player1Wins: number, player2Wins: number, draws: number) => void;
}

export const useGameStore = create<GameState>((set, get) => ({
    roomId: null,
    roomUrl: null,
    myPlayerNumber: null,
    myConnectionId: null,
    opponentConnectionId: null,
    board: EMPTY_BOARD,
    currentTurn: 1,
    status: 'waiting',
    winner: null,
    lastMove: null,
    error: null,
    rematchRequested: false,
    waitingForOpponent: true,
    initialLoad: false,
    stats: null,

    setRoom: (roomId, roomUrl) => set({ roomId, roomUrl }),

    setPlayerJoined: ({ roomId, connectionId, playerNumber, isMe }) => {
        if (isMe) {
            const isFirstPlayer = playerNumber === 1;

            set({
                roomId,
                myPlayerNumber: playerNumber,
                myConnectionId: connectionId,
                waitingForOpponent: isFirstPlayer,
                status: isFirstPlayer ? 'waiting' : 'playing',
                currentTurn: 1,
                board: EMPTY_BOARD,
                winner: null,
                lastMove: null,
                rematchRequested: false,
                error: null,
                initialLoad: false,
            });
        } else {
            set({
                roomId,
                opponentConnectionId: connectionId,
                waitingForOpponent: false,
                status: 'playing',
                currentTurn: 1,
                board: EMPTY_BOARD,
                winner: null,
                lastMove: null,
                rematchRequested: false,
                error: null,
                initialLoad: false,
            });
        }
    },

    setStats: (player1Wins: number, player2Wins: number, draws: number) =>
        set({ stats: { player1Wins, player2Wins, draws } }),

    setMoveMade: (row, col, connectionId) => {
        const state = get();

        if (state.board[row][col] !== null) return;

        const symbol =
            connectionId === state.myConnectionId
                ? state.myPlayerNumber === 1 ? 'X' : 'O'
                : state.myPlayerNumber === 1 ? 'O' : 'X';

        // Создаём полностью новый board
        const newBoard: Board = [
            [...state.board[0]],
            [...state.board[1]],
            [...state.board[2]],
        ];
        newBoard[row][col] = symbol;

        console.log('>>> setMoveMade setting:', { newBoard, row, col, symbol });

        set({
            board: newBoard,
            lastMove: { row, col },
            currentTurn: state.currentTurn === 1 ? 2 : 1,
            status: 'playing',
            waitingForOpponent: false,
            initialLoad: false,
        });
    },

    setGameOver: (winner) => {
        set({
            status: 'finished',
            winner,
            initialLoad: false
        });

    },

    setRematchRequested: (requested) => set({ rematchRequested: requested }),

    resetBoard: () =>
        set({
            board: EMPTY_BOARD,
            status: 'playing',
            winner: null,
            lastMove: null,
            currentTurn: 1,
            rematchRequested: false,
            error: null,
            initialLoad: false,
        }),

    resetAll: () =>
        set({
            roomId: null,
            roomUrl: null,
            myPlayerNumber: null,
            myConnectionId: null,
            opponentConnectionId: null,
            board: EMPTY_BOARD,
            currentTurn: 1,
            status: 'waiting',
            winner: null,
            lastMove: null,
            error: null,
            rematchRequested: false,
            waitingForOpponent: true,
            initialLoad: false,
            stats: null,
        }),

    initFromRoom: (room, myPlayerId) => {
        const board: Board = [
            [null, null, null],
            [null, null, null],
            [null, null, null],
        ];

        if (room.gameArea && room.gameArea.length === 9) {
            for (let i = 0; i < 9; i++) {
                const row = Math.floor(i / 3);
                const col = i % 3;
                board[row][col] =
                    room.gameArea[i] === 1 ? 'X' : room.gameArea[i] === 2 ? 'O' : null;
            }
        }

        const isFirst = room.firstPlayerId === myPlayerId;
        const isSecond = room.secondPlayerId === myPlayerId;
        const imJoiningAsSecond = !isFirst && !isSecond && !!room.firstPlayerId;

        const myPlayerNumber: 1 | 2 | null = isFirst ? 1 : isSecond ? 2 : imJoiningAsSecond ? 2 : null;

        const hasSecondPlayer = !!room.secondPlayerId || imJoiningAsSecond;
        const isFinished = room.currentPlayerStep === 0;

        const gameStatus: GameStatus = !hasSecondPlayer
            ? 'waiting'
            : isFinished
                ? 'finished'
                : 'playing';

        set({
            roomId: room.id,
            roomUrl: room.url,
            myPlayerNumber,
            myConnectionId: hubService.connectionId,
            opponentConnectionId: isFirst
                ? room.secondPlayerConnectionId
                : room.firstPlayerConnectionId,
            board,
            currentTurn: (room.currentPlayerStep as 1 | 2) || 1,
            status: gameStatus,
            winner: null,
            waitingForOpponent: gameStatus === 'waiting',
            initialLoad: isFinished,
            error: null,
        });
    },

    setError: (error) => set({ error }),
}));