import axios from 'axios';
import type { EnvironmentConfig, ConnectionStatus, MetadataResult, ComparisonRun } from '../types';

const http = axios.create({ baseURL: '/api/v1' });

export interface ConnectResponse {
  sessionId: string;
  connections: ConnectionStatus[];
}

export const authApi = {
  connect: (environments: EnvironmentConfig[]) =>
    http.post<ConnectResponse>('/auth/connect', { environments }).then(r => r.data),
};

export const metadataApi = {
  resolve: (names: string, environmentKey: string, baseUrl: string) =>
    http.get<{ resolved: MetadataResult[]; unresolved: string[] }>('/metadata/resolve', {
      params: { names, environmentKey, baseUrl },
    }).then(r => r.data),
};

export const compareApi = {
  run: (payload: unknown) =>
    http.post<ComparisonRun>('/compare', payload).then(r => r.data),
};

export const exportApi = {
  download: async (result: unknown, format: 'excel' | 'csv' | 'json') => {
    const resp = await http.post('/export', result, {
      params: { format },
      responseType: 'blob',
    });
    const url = URL.createObjectURL(resp.data as Blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `comparison.${format === 'excel' ? 'xlsx' : format}`;
    a.click();
    URL.revokeObjectURL(url);
  },
};
