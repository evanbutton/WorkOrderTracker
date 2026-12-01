const TOKEN_KEY = 'wot.session';

export const STATUSES = ['Open', 'InProgress', 'OnHold', 'Completed', 'Cancelled'];
export const PRIORITIES = ['Low', 'Medium', 'High', 'Critical'];

export function loadSession() {
  try {
    const raw = sessionStorage.getItem(TOKEN_KEY);
    return raw ? JSON.parse(raw) : null;
  } catch {
    return null;
  }
}

export function saveSession(session) {
  try {
    if (session) sessionStorage.setItem(TOKEN_KEY, JSON.stringify(session));
    else sessionStorage.removeItem(TOKEN_KEY);
  } catch {
    // Storage can be unavailable (private mode); the app still works for this page load.
  }
}

export class ApiError extends Error {
  constructor(status, message, errors) {
    super(message);
    this.status = status;
    this.errors = errors ?? null;
  }
}

async function request(path, { method = 'GET', body, token } = {}) {
  const headers = {};
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  if (token) headers.Authorization = `Bearer ${token}`;

  const response = await fetch(path, {
    method,
    headers,
    body: body !== undefined ? JSON.stringify(body) : undefined,
  });

  if (response.status === 204) return null;

  const text = await response.text();
  const data = text ? JSON.parse(text) : null;

  if (!response.ok) {
    // ASP.NET Core returns ProblemDetails; validation failures add an `errors` map.
    const message = data?.title ?? `Request failed (${response.status})`;
    throw new ApiError(response.status, message, data?.errors);
  }
  return data;
}

export const api = {
  login: (email, password) => request('/api/auth/login', { method: 'POST', body: { email, password } }),
  register: (email, displayName, password) =>
    request('/api/auth/register', { method: 'POST', body: { email, displayName, password } }),

  listWorkOrders: (token, { status, priority, search, page = 1, pageSize = 10 } = {}) => {
    const params = new URLSearchParams({ page, pageSize });
    if (status) params.set('status', status);
    if (priority) params.set('priority', priority);
    if (search) params.set('search', search);
    return request(`/api/work-orders?${params}`, { token });
  },
  createWorkOrder: (token, body) => request('/api/work-orders', { method: 'POST', body, token }),
  updateWorkOrder: (token, id, body) => request(`/api/work-orders/${id}`, { method: 'PUT', body, token }),
  deleteWorkOrder: (token, id) => request(`/api/work-orders/${id}`, { method: 'DELETE', token }),
};
