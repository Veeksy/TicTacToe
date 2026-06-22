import { HubConnectionBuilder, HubConnection, LogLevel } from '@microsoft/signalr';
import type {
    PlayerJoinedEvent,
    MoveMadeEvent,
    GameOverEvent,
    RematchRequestedEvent,
    RematchAcceptedEvent,
    PlayerReconnectedEvent,
    GameStatsEvent,
} from '../types/game';

type EventCallback<T = any> = (data: T) => void;

class HubService {
    private connection: HubConnection | null = null;
    private listeners = new Map<string, Set<EventCallback>>();
    private registeredEvents = new Set<string>();

    async start(): Promise<void> {
        this.connection = new HubConnectionBuilder()
            .withUrl('http://localhost:8080/hub')
            .withAutomaticReconnect()
            .configureLogging(LogLevel.Information)
            .build();

        this.registerEvent<PlayerJoinedEvent>('PlayerJoined');
        this.registerEvent<GameStatsEvent>('GameStats');
        this.registerEvent<MoveMadeEvent>('MoveMade');
        this.registerEvent<GameOverEvent>('GameOver');
        this.registerEvent<RematchRequestedEvent>('RematchRequested');
        this.registerEvent<RematchAcceptedEvent>('RematchAccepted');
        this.registerEvent<PlayerReconnectedEvent>('PlayerReconnected');

        await this.connection.start();
    }

    private registerEvent<T>(eventName: string): void {
        this.registeredEvents.add(eventName);

        this.connection!.on(eventName, (data: T) => {
            this.listeners.get(eventName)?.forEach(cb => cb(data));
        });
    }

    on<T>(event: string, callback: EventCallback<T>): () => void {
        if (!this.listeners.has(event)) {
            this.listeners.set(event, new Set());
        }
        this.listeners.get(event)!.add(callback);
        return () => {
            this.listeners.get(event)?.delete(callback);
        };
    }

    async invoke(method: string, ...args: any[]): Promise<any> {
        if (!this.connection) throw new Error('Нет подключения к серверу');
        return this.connection.invoke(method, ...args);
    }

    get connectionId(): string | null {
        return this.connection?.connectionId ?? null;
    }
}

export const hubService = new HubService();