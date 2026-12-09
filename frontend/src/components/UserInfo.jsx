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
        maxWidth: "420px",
        padding: "12px 16px",
        marginBottom: "16px",
        borderRadius: "10px",
        backgroundColor: "#161b26",
        border: "1px solid #263044",
      }}
    >
      <p id="user-info-text" style={{ margin: 0, color: "#e2e8f0", fontWeight: 500 }}>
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
            border: "1px solid #475569",
            backgroundColor: "#1e293b",
            color: "#f8fafc",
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
