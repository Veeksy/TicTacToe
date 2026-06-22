import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { useHubConnection } from './hooks/useHubConnection';
import { JoinScreen } from './components/JoinScreen';
import { GameScreen } from './components/GameScreen';

function App() {
  const isConnected = useHubConnection();

  if (!isConnected) {
    return (
      <div className="loading-screen">
        <h2>Подключение к серверу...</h2>
      </div>
    );
  }

  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<JoinScreen />} />
        <Route path="/room/:roomUrl" element={<GameScreen />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;