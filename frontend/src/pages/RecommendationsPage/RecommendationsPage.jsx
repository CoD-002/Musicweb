import { useContext, useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { AuthContext } from "../../context/AuthContext";
import { getRecommendations } from "../../api/tracks";
import TrackGrid from "../../components/TrackGrid/TrackGrid.jsx";
import "./RecommendationsPage.css";

export default function RecommendationsPage() {
  const { user } = useContext(AuthContext);
  const [tracks, setTracks] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!user) {
      setTracks([]);
      return;
    }
    async function load() {
      setLoading(true);
      setError("");
      try {
        setTracks(await getRecommendations());
      } catch (err) {
        setError(err.message || "Не удалось загрузить рекомендации");
      } finally {
        setLoading(false);
      }
    }
    load();
  }, [user]);

  if (!user) {
    return (
      <section className="recommendations-page">
        <h1 className="recommendations-page__title">Рекомендации для вас</h1>
        <p className="search-page__status">
          Чтобы получать персональные рекомендации,{" "}
          <Link to="/user" style={{ color: "#059669", fontWeight: 700 }}>войдите в аккаунт</Link>.
        </p>
      </section>
    );
  }

  return (
    <section className="recommendations-page">
      <h1 className="recommendations-page__title">Рекомендации для вас</h1>
      <p className="recommendations-page__subtitle">
        Персональная подборка треков на основе ваших лайков и любимых жанров.
      </p>

      {loading && <p className="search-page__status">Подбираем рекомендации...</p>}
      {!loading && error && <p className="search-page__status search-page__status--error">{error}</p>}
      {!loading && !error && tracks.length === 0 && (
        <p className="search-page__status">
          Пока недостаточно данных для рекомендаций. Поставьте «♡ Лайк» нескольким трекам на странице поиска!
        </p>
      )}
      {!loading && !error && tracks.length > 0 && <TrackGrid tracks={tracks} />}
    </section>
  );
}
