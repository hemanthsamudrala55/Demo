import { useState } from 'react';
import EnvironmentPanel from '../components/EnvironmentPanel/EnvironmentPanel';
import TableSelector from '../components/TableSelector/TableSelector';
import ComparisonGrid from '../components/ComparisonGrid/ComparisonGrid';
import ExportBar from '../components/ExportBar/ExportBar';
import { authApi, compareApi } from '../services/api';
import { useAppStore } from '../store';
import type { EnvironmentConfig, ObjectComparisonResult } from '../types';

export default function Dashboard() {
  const { sessionId, connections, setSessionId, setConnections } = useAppStore();
  const [connectLoading, setConnectLoading] = useState(false);
  const [compareLoading, setCompareLoading] = useState(false);
  const [results, setResults] = useState<ObjectComparisonResult[]>([]);
  const [error, setError] = useState<string | null>(null);

  const handleConnect = async (envs: EnvironmentConfig[]) => {
    setConnectLoading(true);
    setError(null);
    try {
      const resp = await authApi.connect(envs);
      setSessionId(resp.sessionId);
      setConnections(resp.connections);
    } catch (e) {
      setError('Connection failed. Check environment configuration.');
    } finally {
      setConnectLoading(false);
    }
  };

  const handleCompare = async (tableNames: string, keyField: string, fields: string) => {
    if (!sessionId) return;
    setCompareLoading(true);
    setError(null);
    try {
      const objects = tableNames.split(';').filter(Boolean).map(name => ({
        name: name.trim(),
        type: 'raw_table',
        keyField,
        fieldsToCompare: fields.split(',').map(f => f.trim()).filter(Boolean),
        companyId: connections[0]?.companyId ?? '',
      }));
      const run = await compareApi.run({ sessionId, objects, options: {} });
      setResults(run.results);
    } catch (e) {
      setError('Comparison failed. Ensure the backend is running and environments are connected.');
    } finally {
      setCompareLoading(false);
    }
  };

  const isConnected = connections.every(c => c.status === 'connected') && connections.length > 0;

  return (
    <div style={{ maxWidth: 1200, margin: '0 auto', padding: '24px 16px' }}>
      <header style={{ marginBottom: 24 }}>
        <h1 style={{ color: '#111827', fontSize: 24, fontWeight: 700 }}>D365 F&O Environment Comparator</h1>
        <p style={{ color: '#6b7280', marginTop: 4, fontSize: 14 }}>
          Compare data across Dynamics 365 Finance & Operations environments
        </p>
      </header>

      {connections.length > 0 && (
        <div style={{ display: 'flex', gap: 8, marginBottom: 16, flexWrap: 'wrap' }}>
          {connections.map(c => (
            <span key={c.key} style={{
              padding: '4px 12px', borderRadius: 16, fontSize: 12, fontWeight: 500,
              background: c.status === 'connected' ? '#d1fae5' : '#fee2e2',
              color: c.status === 'connected' ? '#065f46' : '#991b1b'
            }}>
              {c.displayName}: {c.status}
            </span>
          ))}
        </div>
      )}

      {error && (
        <div style={{ background: '#fef2f2', border: '1px solid #fecaca', borderRadius: 8, padding: '10px 14px', marginBottom: 16, color: '#dc2626', fontSize: 13 }}>
          {error}
        </div>
      )}

      <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
        <EnvironmentPanel onConnect={handleConnect} loading={connectLoading} />

        <TableSelector
          onCompare={handleCompare}
          loading={compareLoading}
          disabled={!isConnected}
        />

        {results.length > 0 && (
          <section>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 }}>
              <h2 style={{ color: '#111827', fontSize: 18 }}>Comparison Results</h2>
              <ExportBar result={results[0]} />
            </div>
            <ComparisonGrid results={results} />
          </section>
        )}
      </div>
    </div>
  );
}
