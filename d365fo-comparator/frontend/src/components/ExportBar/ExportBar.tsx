import { exportApi } from '../../services/api';
import type { ObjectComparisonResult } from '../../types';

interface Props {
  result: ObjectComparisonResult;
}

export default function ExportBar({ result }: Props) {
  const download = (format: 'excel' | 'csv' | 'json') => exportApi.download(result, format);

  return (
    <div style={{ display: 'flex', gap: 8 }}>
      <button onClick={() => download('excel')} style={btnStyle('#16a34a')}>Export Excel</button>
      <button onClick={() => download('csv')}   style={btnStyle('#2563eb')}>Export CSV</button>
      <button onClick={() => download('json')}  style={btnStyle('#7c3aed')}>Export JSON</button>
    </div>
  );
}

const btnStyle = (bg: string): React.CSSProperties => ({
  background: bg, color: '#fff', border: 'none', padding: '7px 16px',
  borderRadius: 6, fontSize: 13, cursor: 'pointer'
});
