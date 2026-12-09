import { useContext } from "react";
import { AuthContext } from "../context/AuthContext";
import LoginForm from "../components/LoginForm";
import UserInfo from "../components/UserInfo";

export default function UserInfoPage() {
  const { user } = useContext(AuthContext);

  return (
    <section className="search-page">
      <h1 className="page-title">{user ? "Профиль пользователя" : "Вход в аккаунт"}</h1>
      {!user && <LoginForm />}
      <UserInfo />
    </section>
  );
}
