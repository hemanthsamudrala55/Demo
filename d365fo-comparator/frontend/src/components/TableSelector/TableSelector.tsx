import { useState } from 'react';

interface Props {
  onCompare: (tableNames: string, keyField: string, fields: string) => void;
  loading?: boolean;
  disabled?: boolean;
}

export default function TableSelector({ onCompare, loading, disabled }: Props) {
  const [tableNames, setTableNames] = useState('CustTable');
  const [keyField, setKeyField] = useState('AccountNum');
  const [fields, setFields] = useState('CustGroup,CreditMax,Blocked,PaymTermId');

  return (
    <div style={{ background: '#fff', borderRadius: 8, padding: 16, border: '1px solid #e5e7eb' }}>
      <h2 style={{ marginBottom: 16, color: '#111827' }}>Table / Entity Selection</h2>
      <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 12, marginBottom: 16 }}>
        <div>
          <label style={{ display: 'block', fontSize: 12, color: '#6b7280', marginBottom: 2 }}>
            Table Names (semicolon-separated)
          </label>
          <input
            value={tableNames}
            onChange={e => setTableNames(e.target.value)}
            placeholder="CustTable;VendTable"
            disabled={disabled}
            style={{ width: '100%', padding: '6px 10px', border: '1px solid #d1d5db', borderRadius: 6, fontSize: 13 }}
          />
        </div>
        <div>
          <label style={{ display: 'block', fontSize: 12, color: '#6b7280', marginBottom: 2 }}>Key Field</label>
          <input
            value={keyField}
            onChange={e => setKeyField(e.target.value)}
            placeholder="AccountNum"
            disabled={disabled}
            style={{ width: '100%', padding: '6px 10px', border: '1px solid #d1d5db', borderRadius: 6, fontSize: 13 }}
          />
        </div>
        <div>
          <label style={{ display: 'block', fontSize: 12, color: '#6b7280', marginBottom: 2 }}>
            Fields to Compare (comma-separated)
          </label>
          <input
            value={fields}
            onChange={e => setFields(e.target.value)}
            placeholder="CustGroup,CreditMax"
            disabled={disabled}
            style={{ width: '100%', padding: '6px 10px', border: '1px solid #d1d5db', borderRadius: 6, fontSize: 13 }}
          />
        </div>
      </div>
      <button
        onClick={() => onCompare(tableNames, keyField, fields)}
        disabled={loading || disabled}
        style={{
          background: '#059669', color: '#fff', border: 'none', padding: '10px 24px',
          borderRadius: 6, fontSize: 14, cursor: (loading || disabled) ? 'not-allowed' : 'pointer',
          opacity: (loading || disabled) ? 0.6 : 1
        }}
      >
        {loading ? 'Comparing...' : 'Run Comparison'}
      </button>
      {disabled && (
        <span style={{ marginLeft: 12, fontSize: 12, color: '#6b7280' }}>Connect environments first</span>
      )}
    </div>
  );
}
