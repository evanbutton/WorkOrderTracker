import { useState } from 'react';
import { PRIORITIES } from '../api.js';

const empty = { title: '', description: '', priority: 'Medium', station: '', dueDate: '' };

export default function WorkOrderForm({ onCreate }) {
  const [form, setForm] = useState(empty);
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);

  const update = (field) => (e) => setForm({ ...form, [field]: e.target.value });

  async function handleSubmit(e) {
    e.preventDefault();
    setError('');
    setBusy(true);
    try {
      await onCreate({
        title: form.title,
        description: form.description || null,
        priority: form.priority,
        station: form.station || null,
        // <input type="date"> gives "YYYY-MM-DD"; send it as midnight UTC.
        dueDateUtc: form.dueDate ? `${form.dueDate}T00:00:00Z` : null,
      });
      setForm(empty);
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <form className="card form" onSubmit={handleSubmit}>
      <h2>New work order</h2>

      <label>
        Title
        <input required maxLength={200} value={form.title} onChange={update('title')} />
      </label>

      <label>
        Station
        <input maxLength={100} placeholder="e.g. Line 3 – Weld Cell B" value={form.station} onChange={update('station')} />
      </label>

      <div className="row">
        <label>
          Priority
          <select value={form.priority} onChange={update('priority')}>
            {PRIORITIES.map((p) => (
              <option key={p}>{p}</option>
            ))}
          </select>
        </label>

        <label>
          Due date
          <input type="date" value={form.dueDate} onChange={update('dueDate')} />
        </label>
      </div>

      <label>
        Description
        <textarea rows={3} maxLength={4000} value={form.description} onChange={update('description')} />
      </label>

      {error && <p className="error" role="alert">{error}</p>}

      <button type="submit" disabled={busy}>
        {busy ? 'Saving…' : 'Create'}
      </button>
    </form>
  );
}
