import { useState } from "react";
import { registerUser } from "../api/auth.js";
import "./RegisterForm.css";

export default function RegisterForm() {
  const [userName, setUserName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");
    setSuccess("");

    const trimmedUserName = userName.trim();
    const trimmedEmail = email.trim();

    if (password !== confirmPassword) {
      setError("Пароли не совпадают");
      return;
    }

    try {
      await registerUser({
        userName: trimmedUserName,
        email: trimmedEmail,
        password,
      });
      setSuccess("Регистрация выполнена");
      setUserName("");
      setEmail("");
      setPassword("");
      setConfirmPassword("");
    } catch {
      setError("Не удалось зарегистрироваться. Проверьте данные");
    }
  }

  return (
    <form className="register-form" onSubmit={handleSubmit}>
      <div className="register-form__field">
        <label className="register-form__label" htmlFor="register-username">
          Логин
        </label>
        <input
          id="register-username"
          className="register-form__input"
          type="text"
          value={userName}
          onChange={(e) => setUserName(e.target.value)}
          placeholder="Введите логин (от 3 символов)"
          required
        />
      </div>

      <div className="register-form__field">
        <label className="register-form__label" htmlFor="register-email">
          Email
        </label>
        <input
          id="register-email"
          className="register-form__input"
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          placeholder="example@mail.com"
          required
        />
      </div>

      <div className="register-form__field">
        <label className="register-form__label" htmlFor="register-password">
          Пароль
        </label>
        <input
          id="register-password"
          className="register-form__input"
          type="password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          placeholder="Не менее 6 символов"
          required
        />
      </div>

      <div className="register-form__field">
        <label className="register-form__label" htmlFor="register-confirm-password">
          Подтверждение пароля
        </label>
        <input
          id="register-confirm-password"
          className="register-form__input"
          type="password"
          value={confirmPassword}
          onChange={(e) => setConfirmPassword(e.target.value)}
          placeholder="Повторите пароль"
          required
        />
      </div>

      {error && (
        <p className="register-form__message register-form__message--error" role="alert">
          {error}
        </p>
      )}

      {success && (
        <p className="register-form__message register-form__message--success" role="status">
          {success}
        </p>
      )}

      <button className="register-form__submit" type="submit">
        Зарегистрироваться
      </button>
    </form>
  );
}
