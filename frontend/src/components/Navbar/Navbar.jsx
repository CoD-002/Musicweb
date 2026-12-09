import { NavLink } from "react-router-dom";
import "./Navbar.css";

const NAV_ITEMS = [
  { to: "/", label: "Поиск", end: true },
  { to: "/playlists", label: "Плейлисты" },
  { to: "/recommendations", label: "Рекомендации" },
  { to: "/history", label: "История" },
  { to: "/register", label: "Регистрация" },
  { to: "/user", label: "Вход" },
];

export default function Navbar({ userName }) {
  return (
    <nav className="navbar" aria-label="Основная навигация">
      <div className="navbar__inner">
        <ul className="navbar__links">
          {NAV_ITEMS.map(({ to, label, end }) => (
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
          <span className="navbar__user">{userName}</span>
          <button type="button" className="navbar__logout">
            Выход
          </button>
        </div>
      </div>
    </nav>
  );
}
