import { Link, NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Navbar({ onLogout }) {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = async () => {
    if (onLogout) {
      await onLogout();
    } else {
      await logout();
    }
    navigate('/login');
  };

  return (
    <header className="topbar">
      <div className="topbar-inner">
        <Link to="/" className="brand">MusicStream</Link>
        {user ? (
          <nav className="nav-links" aria-label="Основная навигация">
            <NavLink to="/" end>Поиск</NavLink>
            <NavLink to="/playlists">Плейлисты</NavLink>
            <NavLink to="/recommendations">Рекомендации</NavLink>
            <NavLink to="/history">История</NavLink>
            {user.role === 'Admin' && <NavLink to="/admin">Админ-панель</NavLink>}
          </nav>
        ) : null}
        <div className="auth-actions">
          {user ? (
            <>
              <span className="user-badge">{user.userName} ({user.role})</span>
              <button type="button" className="btn btn-secondary" onClick={handleLogout}>
                Выход
              </button>
            </>
          ) : (
            <>
              <Link to="/login" className="btn btn-secondary">Вход</Link>
              <Link to="/register" className="btn btn-primary">Регистрация</Link>
            </>
          )}
        </div>
      </div>
    </header>
  );
}