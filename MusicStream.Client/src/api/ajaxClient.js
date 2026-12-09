const API_BASE = import.meta.env.VITE_API_URL || '';

export class ApiError extends Error {
  constructor(status, message, details = null) {
    super(message);
    this.status = status;
    this.details = details;
  }
}

const AUTH_ENDPOINTS = ['/api/auth/login', '/api/auth/register'];

function clearSessionStorage() {
  localStorage.removeItem('ms_token');
  localStorage.removeItem('ms_user');
}

export async function ajaxRequest(endpoint, options = {}) {
  const token = localStorage.getItem('ms_token');
  const headers = {
    'Content-Type': 'application/json',
    'X-Requested-With': 'XMLHttpRequest',
    ...(options.headers || {})
  };

  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  let response;
  try {
    response = await fetch(`${API_BASE}${endpoint}`, {
      ...options,
      headers
    });
  } catch {
    if (options.signal?.aborted) {
      throw new ApiError(0, 'Запрос отменён');
    }
    throw new ApiError(0, 'Сервер недоступен. Проверьте соединение');
  }

  if (response.status === 204) return null;

  const text = await response.text();
  let data = null;
  if (text) {
    try {
      data = JSON.parse(text);
    } catch {
      data = { message: text };
    }
  }

  if (!response.ok) {
    if (response.status === 401 && !AUTH_ENDPOINTS.some((p) => endpoint.startsWith(p))) {
      clearSessionStorage();
      if (!window.location.pathname.startsWith('/login')) {
        window.location.assign('/login');
      }
    }

    const message = data?.message || data?.error || extractValidationMessage(data) || `Ошибка запроса (${response.status})`;
    throw new ApiError(response.status, message, data);
  }

  return data;
}

function extractValidationMessage(data) {
  if (!data || typeof data !== 'object' || !data.errors) return null;
  const firstKey = Object.keys(data.errors)[0];
  if (!firstKey) return null;
  const list = data.errors[firstKey];
  return Array.isArray(list) && list.length > 0 ? list[0] : null;
}

export const ajax = {
  get: (url, signal) => ajaxRequest(url, { method: 'GET', signal }),
  post: (url, body, signal) => ajaxRequest(url, { method: 'POST', body: JSON.stringify(body), signal }),
  put: (url, body, signal) => ajaxRequest(url, { method: 'PUT', body: JSON.stringify(body), signal }),
  delete: (url, signal) => ajaxRequest(url, { method: 'DELETE', signal })
};
