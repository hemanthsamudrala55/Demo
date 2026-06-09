import { useState } from 'react';
import type { ObjectComparisonResult, ChangedRecord } from '../../types';

interface Props {
  results: ObjectComparisonResult[];
}

function DiffRow({ record }: { record: ChangedRecord }) {
  const [expanded, setExpanded] = useState(false);
  return (
    <>
      <tr
        onClick={() => setExpanded(e => !e)}
        style={{ cursor: 'pointer', background: expanded ? '#fef9c3' : undefined }}
      >
        <td style={tdStyle}>{record.key}</td>
        <td style={tdStyle}>{record.differences.length} field(s)</td>
        <td style={tdStyle}><span style={{ color: '#2563eb' }}>{expanded ? '▲ Hide' : '▼ Show'}</span></td>
      </tr>
      {expanded && record.differences.map(d => (
        <tr key={d.fieldName} style={{ background: '#fffbeb' }}>
          <td style={{ ...tdStyle, paddingLeft: 32, color: '#6b7280', fontSize: 12 }}>{d.fieldName}</td>
          <td style={{ ...tdStyle, color: '#dc2626' }}>{d.env1Value ?? '(null)'}</td>
          <td style={{ ...tdStyle, color: '#16a34a' }}>{d.env2Value ?? '(null)'}</td>
        </tr>
      ))}
    </>
  );
}

const tdStyle: React.CSSProperties = { padding: '8px 12px', borderBottom: '1px solid #f3f4f6' };
const thStyle: React.CSSProperties = { padding: '10px 12px', background: '#f9fafb', textAlign: 'left', fontSize: 12, color: '#374151', fontWeight: 600 };

export default function ComparisonGrid({ results }: Props) {
  const sorted = [...results].sort((a, b) =>
    (b.hasDifferences ? 1 : 0) - (a.hasDifferences ? 1 : 0) || b.changedCount - a.changedCount
  );

  return (
    <div>
      {sorted.map(obj => (
        <div key={obj.objectName} style={{ background: '#fff', borderRadius: 8, border: '1px solid #e5e7eb', marginBottom: 16 }}>
          <div style={{ padding: '12px 16px', borderBottom: '1px solid #e5e7eb', display: 'flex', alignItems: 'center', gap: 16 }}>
            <h3 style={{ color: '#111827', fontSize: 16 }}>{obj.objectName}</h3>
            <Pill label={`${obj.changedCount} changed`} color={obj.changedCount > 0 ? '#dc2626' : '#6b7280'} />
            <Pill label={`${obj.missingInEnv1Count} missing env1`} color={obj.missingInEnv1Count > 0 ? '#d97706' : '#6b7280'} />
            <Pill label={`${obj.missingInEnv2Count} missing env2`} color={obj.missingInEnv2Count > 0 ? '#d97706' : '#6b7280'} />
            <Pill label={`${obj.matchedCount} matched`} color="#16a34a" />
          </div>

          {obj.changedRecords.length > 0 && (
            <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 13 }}>
              <thead>
                <tr>
                  <th style={thStyle}>Key</th>
                  <th style={thStyle}>Differences</th>
                  <th style={thStyle}></th>
                </tr>
              </thead>
              <tbody>
                {obj.changedRecords.map(r => <DiffRow key={r.key} record={r} />)}
              </tbody>
            </table>
          )}

          {obj.changedRecords.length === 0 && !obj.hasDifferences && (
            <p style={{ padding: 16, color: '#16a34a', fontSize: 13 }}>All records match.</p>
          )}
        </div>
      ))}
    </div>
  );
}

function Pill({ label, color }: { label: string; color: string }) {
  return (
    <span style={{ fontSize: 11, padding: '2px 8px', borderRadius: 12, background: color + '1a', color, fontWeight: 500 }}>
      {label}
    </span>
  );
}
