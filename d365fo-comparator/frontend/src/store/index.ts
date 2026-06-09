import { create } from 'zustand';
import type { EnvironmentConfig, ConnectionStatus, ComparisonRun } from '../types';

interface AppState {
  sessionId: string | null;
  environments: EnvironmentConfig[];
  connections: ConnectionStatus[];
  lastRun: ComparisonRun | null;
  setSessionId: (id: string) => void;
  setEnvironments: (envs: EnvironmentConfig[]) => void;
  setConnections: (conns: ConnectionStatus[]) => void;
  setLastRun: (run: ComparisonRun) => void;
}

export const useAppStore = create<AppState>(set => ({
  sessionId: null,
  environments: [],
  connections: [],
  lastRun: null,
  setSessionId: id => set({ sessionId: id }),
  setEnvironments: envs => set({ environments: envs }),
  setConnections: conns => set({ connections: conns }),
  setLastRun: run => set({ lastRun: run }),
}));
