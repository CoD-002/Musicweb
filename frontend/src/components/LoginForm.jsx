import { useContext, useState } from "react";
import { AuthContext } from "../context/AuthContext";

export default function LoginForm() {
  const { handleLogin } = useContext(AuthContext);
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  async function handleSubmit(event) {
    event.preventDefault();

    try {
      await handleLogin(email, password);
      setPassword("");
    } catch {
      // При неуспешном входе сохраняем значения полей.
    }
  }

  return (
    <form
      onSubmit={handleSubmit}
      style={{
        display: "flex",
        flexDirection: "column",
        gap: "12px",
        maxWidth: "420px",
        padding: "20px",
        marginBottom: "16px",
        borderRadius: "10px",
        backgroundColor: "#161b26",
        border: "1px solid #263044",
      }}
    >
      <label style={{ display: "flex", flexDirection: "column", gap: "6px", color: "#cbd5e1", fontSize: "14px" }}>
        Email
        <input
          id="login-email"
          type="email"
          value={email}
          required
          onChange={(event) => setEmail(event.target.value)}
          placeholder="student@example.com"
          style={{
            padding: "10px 12px",
            borderRadius: "8px",
            border: "1px solid #334155",
            backgroundColor: "#0f172a",
            color: "#f8fafc",
          }}
        />
      </label>
      <label style={{ display: "flex", flexDirection: "column", gap: "6px", color: "#cbd5e1", fontSize: "14px" }}>
        Пароль
        <input
          id="login-password"
          type="password"
          value={password}
          required
          onChange={(event) => setPassword(event.target.value)}
          placeholder="Введите пароль"
          style={{
            padding: "10px 12px",
            borderRadius: "8px",
            border: "1px solid #334155",
            backgroundColor: "#0f172a",
            color: "#f8fafc",
          }}
        />
      </label>
      <button
        id="login-submit"
        type="submit"
        style={{
          padding: "10px 16px",
          borderRadius: "8px",
          border: "none",
          backgroundColor: "#22c55e",
          color: "#052e16",
          fontWeight: 700,
          cursor: "pointer",
        }}
      >
        Войти
      </button>
    </form>
  );
}
