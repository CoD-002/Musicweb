import { useContext } from "react";
import { AuthContext } from "../context/AuthContext";

export default function UserInfo() {
  const { user, handleLogout } = useContext(AuthContext);

  async function handleLogoutClick() {
    try {
      await handleLogout();
    } catch {
      // При неуспешном выходе пользователь остаётся в Context.
    }
  }

  return (
    <div
      className="user-info-bar"
      style={{
        display: "flex",
        alignItems: "center",
        justifyContent: "space-between",
        gap: "12px",
        padding: "12px 16px",
        marginBottom: "18px",
        borderRadius: "14px",
        backgroundColor: "#ffffff",
        border: "1px solid #e2e8f0",
        boxShadow: "0 2px 8px rgba(15, 23, 42, 0.04)",
      }}
    >
      <p id="user-info-text" style={{ margin: 0, color: "#0f172a", fontWeight: 600 }}>
        {user ? `Здравствуйте, ${user.name || user.email}!` : "Вы не вошли в систему"}
      </p>
      {user && (
        <button
          id="auth-logout-btn"
          type="button"
          onClick={handleLogoutClick}
          style={{
            padding: "8px 16px",
            borderRadius: "8px",
            border: "1px solid #cbd5e1",
            backgroundColor: "#f8fafc",
            color: "#334155",
            cursor: "pointer",
            fontWeight: 600,
          }}
        >
          Выход
        </button>
      )}
    </div>
  );
}
