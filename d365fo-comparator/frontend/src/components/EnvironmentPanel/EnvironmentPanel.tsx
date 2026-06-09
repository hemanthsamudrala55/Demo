import { useState } from 'react';
import type { EnvironmentConfig } from '../../types';

interface Props {
  onConnect: (envs: EnvironmentConfig[]) => void;
  loading?: boolean;
}

const emptyEnv = (): EnvironmentConfig => ({
  key: '', displayName: '', baseUrl: '', tenantId: '',
  clientId: '', secretRef: '', companyId: '',
});

export default function EnvironmentPanel({ onConnect, loading }: Props) {
  const [env1, setEnv1] = useState<EnvironmentConfig>({ ...emptyEnv(), key: 'env1', displayName: 'Environment 1' });
  const [env2, setEnv2] = useState<EnvironmentConfig>({ ...emptyEnv(), key: 'env2', displayName: 'Environment 2' });

  const field = (
    label: string,
    value: string,
    onChange: (v: string) => void,
    type = 'text'
  ) => (
    <div style={{ marginBottom: 8 }}>
      <label style={{ display: 'block', fontSize: 12, color: '#6b7280', marginBottom: 2 }}>{label}</label>
      <input
        type={type}
        value={value}
        onChange={e => onChange(e.target.value)}
        style={{ width: '100%', padding: '6px 10px', border: '1px solid #d1d5db', borderRadius: 6, fontSize: 13 }}
      />
    </div>
  );

  const EnvForm = ({ env, setEnv, title }: { env: EnvironmentConfig; setEnv: (e: EnvironmentConfig) => void; title: string }) => (
    <div style={{ flex: 1, background: '#fff', borderRadius: 8, padding: 16, border: '1px solid #e5e7eb' }}>
      <h3 style={{ marginBottom: 12, color: '#1f2937', fontSize: 15 }}>{title}</h3>
      {field('Display Name', env.displayName, v => setEnv({ ...env, displayName: v }))}
      {field('Base URL', env.baseUrl, v => setEnv({ ...env, baseUrl: v }))}
      {field('Tenant ID', env.tenantId, v => setEnv({ ...env, tenantId: v }))}
      {field('Client ID', env.clientId, v => setEnv({ ...env, clientId: v }))}
      {field('Key Vault Secret Ref', env.secretRef, v => setEnv({ ...env, secretRef: v }))}
      {field('Company ID', env.companyId, v => setEnv({ ...env, companyId: v }))}
    </div>
  );

  return (
    <div>
      <h2 style={{ marginBottom: 16, color: '#111827' }}>Environment Configuration</h2>
      <div style={{ display: 'flex', gap: 16, marginBottom: 16 }}>
        <EnvForm env={env1} setEnv={setEnv1} title="Environment 1" />
        <EnvForm env={env2} setEnv={setEnv2} title="Environment 2" />
      </div>
      <button
        onClick={() => onConnect([env1, env2])}
        disabled={loading}
        style={{
          background: '#2563eb', color: '#fff', border: 'none', padding: '10px 24px',
          borderRadius: 6, fontSize: 14, cursor: loading ? 'not-allowed' : 'pointer',
          opacity: loading ? 0.7 : 1
        }}
      >
        {loading ? 'Connecting...' : 'Connect Environments'}
      </button>
    </div>
  );
}
