import RegisterForm from "../components/RegisterForm.jsx";
import "./RegisterPage.css";

export default function RegisterPage() {
  return (
    <section className="register-page">
      <h1 className="page-title">Регистрация</h1>
      <p className="register-page__subtitle">
        Создайте учётную запись MusicStream для сохранения плейлистов и истории прослушиваний
      </p>
      <RegisterForm />
    </section>
  );
}
