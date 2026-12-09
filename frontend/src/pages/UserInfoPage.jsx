import LoginForm from "../components/LoginForm";
import UserInfo from "../components/UserInfo";

export default function UserInfoPage() {
  return (
    <section className="search-page">
      <h1 className="page-title">Вход в аккаунт</h1>
      <LoginForm />
      <UserInfo />
    </section>
  );
}
