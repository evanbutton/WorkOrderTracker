import { STATUSES } from '../api.js';

const fmt = (iso) => (iso ? new Date(iso).toLocaleDateString() : '—');

export default function WorkOrderTable({ items, onStatusChange, onDelete }) {
  if (items.length === 0) {
    return <p className="empty">No work orders match these filters.</p>;
  }

  return (
    <table>
      <thead>
        <tr>
          <th>Title</th>
          <th>Station</th>
          <th>Priority</th>
          <th>Status</th>
          <th>Due</th>
          <th>Created by</th>
          <th />
        </tr>
      </thead>
      <tbody>
        {items.map((w) => (
          <tr key={w.id}>
            <td>
              <strong>{w.title}</strong>
              {w.description && <div className="muted">{w.description}</div>}
            </td>
            <td>{w.station ?? '—'}</td>
            <td>
              <span className={`pill priority-${w.priority.toLowerCase()}`}>{w.priority}</span>
            </td>
            <td>
              <select value={w.status} onChange={(e) => onStatusChange(w, e.target.value)} aria-label={`Status for ${w.title}`}>
                {STATUSES.map((s) => (
                  <option key={s}>{s}</option>
                ))}
              </select>
            </td>
            <td>{fmt(w.dueDateUtc)}</td>
            <td>{w.createdBy}</td>
            <td>
              <button className="danger" onClick={() => onDelete(w)}>
                Delete
              </button>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
