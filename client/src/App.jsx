import { useCallback, useEffect, useState } from 'react';
import { api, loadSession, saveSession, STATUSES, PRIORITIES } from './api.js';
import LoginForm from './components/LoginForm.jsx';
import WorkOrderForm from './components/WorkOrderForm.jsx';
import WorkOrderTable from './components/WorkOrderTable.jsx';

export default function App() {
  const [session, setSession] = useState(loadSession);
  const [filters, setFilters] = useState({ status: '', priority: '', search: '' });
  const [page, setPage] = useState(1);
  const [data, setData] = useState({ items: [], totalCount: 0, totalPages: 0 });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const signOut = useCallback(() => {
    saveSession(null);
    setSession(null);
  }, []);

  const handleAuthenticated = (s) => {
    saveSession(s);
    setSession(s);
  };

  // Wraps API calls so an expired or invalid token sends the user back to the sign-in screen.
  const guarded = useCallback(
    async (fn) => {
      try {
        return await fn();
      } catch (err) {
        if (err.status === 401) signOut();
        throw err;
      }
    },
    [signOut],
  );

  const token = session?.token;

  const load = useCallback(async () => {
    if (!token) return;
    setLoading(true);
    setError('');
    try {
      const result = await guarded(() => api.listWorkOrders(token, { ...filters, page }));
      setData(result);
    } catch (err) {
      if (err.status !== 401) setError(err.message);
    } finally {
      setLoading(false);
    }
  }, [token, filters, page, guarded]);

  // Debounce so typing in the search box doesn't fire a request per keystroke.
  useEffect(() => {
    const id = setTimeout(load, 250);
    return () => clearTimeout(id);
  }, [load]);

  const updateFilter = (field) => (e) => {
    setFilters({ ...filters, [field]: e.target.value });
    setPage(1);
  };

  const handleCreate = async (body) => {
    await guarded(() => api.createWorkOrder(token, body));
    setPage(1);
    await load();
  };

  const handleStatusChange = async (w, status) => {
    try {
      await guarded(() =>
        api.updateWorkOrder(token, w.id, {
          title: w.title,
          description: w.description,
          priority: w.priority,
          station: w.station,
          dueDateUtc: w.dueDateUtc,
          status,
        }),
      );
      await load();
    } catch (err) {
      if (err.status !== 401) setError(err.message);
    }
  };

  const handleDelete = async (w) => {
    if (!window.confirm(`Delete "${w.title}"?`)) return;
    try {
      await guarded(() => api.deleteWorkOrder(token, w.id));
      await load();
    } catch (err) {
      if (err.status !== 401) setError(err.message);
    }
  };

  if (!session) {
    return (
      <main className="shell narrow">
        <h1>Work Order Tracker</h1>
        <LoginForm onAuthenticated={handleAuthenticated} />
      </main>
    );
  }

  return (
    <main className="shell">
      <header className="topbar">
        <h1>Work Order Tracker</h1>
        <div>
          <span className="muted">{session.displayName}</span>
          <button className="link" onClick={signOut}>
            Sign out
          </button>
        </div>
      </header>

      <div className="layout">
        <aside>
          <WorkOrderForm onCreate={handleCreate} />
        </aside>

        <section className="card">
          <div className="filters">
            <input
              type="search"
              placeholder="Search title or station"
              value={filters.search}
              onChange={updateFilter('search')}
            />
            <select value={filters.status} onChange={updateFilter('status')} aria-label="Filter by status">
              <option value="">All statuses</option>
              {STATUSES.map((s) => (
                <option key={s}>{s}</option>
              ))}
            </select>
            <select value={filters.priority} onChange={updateFilter('priority')} aria-label="Filter by priority">
              <option value="">All priorities</option>
              {PRIORITIES.map((p) => (
                <option key={p}>{p}</option>
              ))}
            </select>
          </div>

          {error && <p className="error" role="alert">{error}</p>}

          <div className={loading ? 'loading' : undefined}>
            <WorkOrderTable items={data.items} onStatusChange={handleStatusChange} onDelete={handleDelete} />
          </div>

          <footer className="pager">
            <span className="muted">{data.totalCount} total</span>
            <div>
              <button disabled={page <= 1} onClick={() => setPage(page - 1)}>
                Previous
              </button>
              <span>
                Page {page} of {Math.max(data.totalPages, 1)}
              </span>
              <button disabled={page >= data.totalPages} onClick={() => setPage(page + 1)}>
                Next
              </button>
            </div>
          </footer>
        </section>
      </div>
    </main>
  );
}
