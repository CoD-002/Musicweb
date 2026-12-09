import { useContext, useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { AuthContext } from "../../context/AuthContext";
import { PlayerContext } from "../../context/PlayerContext";
import { getHistory } from "../../api/history";
import "./HistoryPage.css";

export default function HistoryPage() {
  const { user } = useContext(AuthContext);
  const { playTrack } = useContext(PlayerContext);
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!user) {
      setItems([]);
      return;
    }
    async function load() {
      setLoading(true);
      setError("");
      try {
        setItems(await getHistory());
      } catch (err) {
        setError(err.message || "Не удалось загрузить историю");
      } finally {
        setLoading(false);
      }
    }
    load();
  }, [user]);

  if (!user) {
    return (
      <section className="history-page">
        <h1 className="history-page__title">История прослушиваний</h1>
        <p className="search-page__status">
          Чтобы видеть историю прослушиваний,{" "}
          <Link to="/user" style={{ color: "#059669", fontWeight: 700 }}>войдите в аккаунт</Link>.
        </p>
      </section>
    );
  }

  return (
    <section className="history-page">
      <h1 className="history-page__title">История прослушиваний</h1>

      {loading && <p className="search-page__status">Загрузка истории...</p>}
      {!loading && error && <p className="search-page__status search-page__status--error">{error}</p>}
      {!loading && !error && items.length === 0 && (
        <p className="search-page__status">Вы ещё не слушали треки. Нажмите «▶ Слушать» на любом треке!</p>
      )}
      {!loading && !error && items.length > 0 && (
        <ul className="history-list">
          {items.map((item) => (
            <li key={item.id} className="history-item">
              <div className="history-item__main">
                <span className="history-item__title">{item.track?.title || "Трек"}</span>
                <span className="history-item__artist">
                  {item.track?.artist} · {item.track?.genre}
                </span>
              </div>
              <div className="history-item__meta">
                <span className="history-item__time">
                  {new Date(item.listenedAt).toLocaleString("ru-RU")}
                </span>
                <span>{item.isFullPlay ? "Дослушан" : "Запущен"}</span>
                <span>{item.track?.duration}</span>
                {item.track && (
                  <button
                    type="button"
                    className="track-card__btn track-card__btn--play"
                    onClick={() => playTrack(item.track)}
                  >
                    ▶ Слушать
                  </button>
                )}
              </div>
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}
