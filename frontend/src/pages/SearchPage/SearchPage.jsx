import { useEffect, useState } from "react";
import { getTracks } from "../../api/tracks.js";
import "./SearchPage.css";
import SearchBar from "../../components/SearchBar/SearchBar.jsx";
import GenreFilter from "../../components/GenreFilter/GenreFilter.jsx";
import TrackGrid from "../../components/TrackGrid/TrackGrid.jsx";
import UserInfo from "../../components/UserInfo.jsx";

const GENRES = ["Все", "Rock", "Pop", "Electronic", "Jazz", "Ambient"];

export default function SearchPage() {
  const [tracks, setTracks] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    async function loadTracks() {
      setLoading(true);
      setError("");

      try {
        const data = await getTracks("rock");
        setTracks(data);
      } catch {
        setError("Не удалось загрузить треки");
      } finally {
        setLoading(false);
      }
    }

    loadTracks();
  }, []);

  if (loading) {
    return (
      <section className="search-page">
        <h1 className="page-title">Поиск музыки в каталоге Jamendo</h1>
        <UserInfo />
        <p className="search-page__status">Загрузка треков...</p>
      </section>
    );
  }

  if (error) {
    return (
      <section className="search-page">
        <h1 className="page-title">Поиск музыки в каталоге Jamendo</h1>
        <UserInfo />
        <p className="search-page__status search-page__status--error">{error}</p>
      </section>
    );
  }

  if (tracks.length === 0) {
    return (
      <section className="search-page">
        <h1 className="page-title">Поиск музыки в каталоге Jamendo</h1>
        <UserInfo />
        <p className="search-page__status">Треков пока нет</p>
      </section>
    );
  }

  return (
    <section className="search-page">
      <h1 className="page-title">Поиск музыки в каталоге Jamendo</h1>
        <UserInfo />
      <SearchBar />
      <GenreFilter genres={GENRES} activeGenre="Все" />
      <TrackGrid tracks={tracks} />
    </section>
  );
}
