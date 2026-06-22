import { useEffect, useState } from 'react';
import { hubService } from '../services/hubService';

export function useHubConnection() {
  const [isConnected, setIsConnected] = useState(false);

  useEffect(() => {
    hubService.start().then(() => setIsConnected(true));
  }, []);

  return isConnected;
}