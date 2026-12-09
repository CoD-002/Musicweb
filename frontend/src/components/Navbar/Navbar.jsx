import { useContext } from "react";
import { NavLink } from "react-router-dom";
import { AuthContext } from "../../context/AuthContext";
import "./Navbar.css";

const BASE_NAV_ITEMS = [
  { to: "/", label: "Поиск", end: true },
  { to: "/playlists", label: "Плейлисты" },
  { to: "/recommendations", label: "Рекомендации" },
  { to: "/history", label: "История" },
];

const GUEST_NAV_ITEMS = [
  { to: "/register", label: "Регистрация" },
  { to: "/user", label: "Вход" },
];

export default function Navbar() {
  const { user, handleLogout } = useContext(AuthContext);

  const navItems = user ? BASE_NAV_ITEMS : [...BASE_NAV_ITEMS, ...GUEST_NAV_ITEMS];

  async function onLogoutClick() {
    try {
      await handleLogout();
    } catch {
      // Игнорируем ошибку выхода, состояние останется прежним
    }
  }

  return (
    <nav className="navbar" aria-label="Основная навигация">
      <div className="navbar__inner">
        <ul className="navbar__links">
          {navItems.map(({ to, label, end }) => (
            <li key={to}>
              <NavLink
                to={to}
                end={end}
                className={({ isActive }) =>
                  isActive ? "navbar__link navbar__link--active" : "navbar__link"
                }
              >
                {label}
              </NavLink>
            </li>
          ))}
        </ul>
        <div className="navbar__profile">
          <span className="navbar__user">
            {user ? (user.name || user.email) : "Гость"}
          </span>
          {user && (
            <button type="button" className="navbar__logout" onClick={onLogoutClick}>
              Выход
            </button>
          )}
        </div>
      </div>
    </nav>
  );
}
