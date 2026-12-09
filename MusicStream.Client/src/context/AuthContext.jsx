import { createContext, useContext, useEffect, useState } from 'react';
import { ajax, ApiError } from '../api/ajaxClient';

const AuthContext = createContext(null);

function readStoredUser() {
  const raw = localStorage.getItem('ms_user');
  if (!raw) return null;
  try {
    const parsed = JSON.parse(raw);
    if (parsed && typeof parsed === 'object') return parsed;
    localStorage.removeItem('ms_user');
    return null;
  } catch {
    localStorage.removeItem('ms_user');
    return null;
  }
}

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => readStoredUser());
  const [token, setToken] = useState(() => localStorage.getItem('ms_token'));
  const [loading, setLoading] = useState(Boolean(token));

  useEffect(() => {
    if (!token) {
      setLoading(false);
      return;
    }

    const controller = new AbortController();

    ajax.get('/api/auth/me', controller.signal)
      .then((profile) => {
        setUser(profile);
        localStorage.setItem('ms_user', JSON.stringify(profile));
      })
      .catch((err) => {
        if (err instanceof ApiError && (err.status === 401 || err.status === 403)) {
          clearSession();
        }
        // Network/500 errors: keep session and let the user retry later
      })
      .finally(() => setLoading(false));

    return () => controller.abort();
  }, [token]);

  const saveSession = (authResponse) => {
    localStorage.setItem('ms_token', authResponse.token);
    localStorage.setItem('ms_user', JSON.stringify(authResponse.user));
    setToken(authResponse.token);
    setUser(authResponse.user);
  };

  const clearSession = () => {
    localStorage.removeItem('ms_token');
    localStorage.removeItem('ms_user');
    setToken(null);
    setUser(null);
  };

  const login = async (email, password) => {
    const res = await ajax.post('/api/auth/login', { email, password });
    saveSession(res);
    return res.user;
  };

  const register = async (userName, email, password) => {
    const res = await ajax.post('/api/auth/register', { userName, email, password });
    saveSession(res);
    return res.user;
  };

  const logout = async () => {
    try {
      if (token) await ajax.post('/api/auth/logout', {});
    } catch {
      // Ignore network errors on logout and clear client session
    } finally {
      clearSession();
    }
  };

  return (
    <AuthContext.Provider value={{ user, token, loading, login, register, logout, clearSession }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
