import { Link } from "react-router-dom";
import "./NotFoundPage.css";

export default function NotFoundPage() {
  return (
    <section className="not-found-page">
      <p className="not-found-page__code">404</p>
      <h1 className="not-found-page__title">Страница не найдена</h1>
      <p className="not-found-page__text">
        Запрашиваемый адрес не существует или был перемещён.
      </p>
      <Link to="/" className="not-found-page__link">
        На главную
      </Link>
    </section>
  );
}
