import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useGame } from '../hooks/useGame';

export function JoinScreen() {
    const [url, setUrl] = useState('');
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const { createRoom } = useGame();

    const handleCreate = async () => {
        setLoading(true);
        setError(null);
        try {
            const room = await createRoom();
            navigate(`/room/${room.url}`);
        } catch (err: any) {
            setError(err.message);
        } finally {
            setLoading(false);
        }
    };

    const handleJoin = (e: React.FormEvent) => {
        e.preventDefault();
        const trimmed = url.trim();
        if (!trimmed) return;

        let roomId = trimmed;

        try {
            const urlObj = new URL(trimmed);
            const segments = urlObj.pathname.split('/').filter(Boolean);
            if (segments.length > 0) {
                roomId = segments[segments.length - 1];
            }
        } catch {
            roomId = trimmed;
        }

        navigate(`/room/${roomId}`);
    };

    return (
        <div className="join-screen">
            <h1>Крестики-нолики</h1>

            <button
                className="btn-create"
                onClick={handleCreate}
                disabled={loading}
            >
                {loading ? 'Создание...' : 'Создать комнату'}
            </button>

            <div className="divider">
                <span>или</span>
            </div>

            <form onSubmit={handleJoin} className="join-form">
                <input
                    type="text"
                    placeholder="Введите URL комнаты"
                    value={url}
                    onChange={e => setUrl(e.target.value)}
                />
                <button type="submit" className="btn-join">
                    Присоединиться
                </button>
            </form>

            {error && <div className="error">{error}</div>}
        </div>
    );
}