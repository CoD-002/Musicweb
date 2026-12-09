import { useContext, useState } from "react";
import { AuthContext } from "../context/AuthContext";

export default function LoginForm() {
  const { handleLogin } = useContext(AuthContext);
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");

    try {
      await handleLogin(email.trim(), password);
      setPassword("");
    } catch {
      setError("Неверный email или пароль");
    }
  }

  return (
    <form
      onSubmit={handleSubmit}
      style={{
        display: "flex",
        flexDirection: "column",
        gap: "14px",
        maxWidth: "440px",
        padding: "24px",
        marginBottom: "18px",
        borderRadius: "16px",
        backgroundColor: "#ffffff",
        border: "1px solid #e2e8f0",
        boxShadow: "0 4px 16px rgba(15, 23, 42, 0.05)",
      }}
    >
      <label style={{ display: "flex", flexDirection: "column", gap: "6px", color: "#334155", fontSize: "14px", fontWeight: 600 }}>
        Email
        <input
          id="login-email"
          type="email"
          value={email}
          required
          onChange={(event) => setEmail(event.target.value)}
          placeholder="admin@musicstream.local"
          style={{
            padding: "10px 14px",
            borderRadius: "10px",
            border: "1px solid #cbd5e1",
            backgroundColor: "#f8fafc",
            color: "#0f172a",
          }}
        />
      </label>
      <label style={{ display: "flex", flexDirection: "column", gap: "6px", color: "#334155", fontSize: "14px", fontWeight: 600 }}>
        Пароль
        <input
          id="login-password"
          type="password"
          value={password}
          required
          onChange={(event) => setPassword(event.target.value)}
          placeholder="Введите пароль"
          style={{
            padding: "10px 14px",
            borderRadius: "10px",
            border: "1px solid #cbd5e1",
            backgroundColor: "#f8fafc",
            color: "#0f172a",
          }}
        />
      </label>
      {error && (
        <p
          id="login-error"
          role="alert"
          style={{
            margin: 0,
            padding: "10px 12px",
            borderRadius: "10px",
            backgroundColor: "#fef2f2",
            border: "1px solid #fca5a5",
            color: "#b91c1c",
            fontSize: "0.9rem",
            fontWeight: 600,
          }}
        >
          {error}
        </p>
      )}
      <button
        id="login-submit"
        type="submit"
        style={{
          padding: "11px 18px",
          borderRadius: "999px",
          border: "none",
          backgroundColor: "#10b981",
          color: "#ffffff",
          fontWeight: 700,
          cursor: "pointer",
        }}
      >
        Войти
      </button>
    </form>
  );
}
