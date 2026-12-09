import { useCallback, useEffect, useState } from "react";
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
  const [activeGenre, setActiveGenre] = useState("Rock");

  const runSearch = useCallback(async ({ q = "", genre = "", artist = "" }) => {
    setLoading(true);
    setError("");

    const cleanQ = q.trim();
    const cleanGenre = genre.trim();
    const cleanArtist = artist.trim();

    if (!cleanQ && !cleanGenre && !cleanArtist) {
      try {
        const data = await getTracks({ q: "rock" });
        setTracks(data);
      } catch (err) {
        setError(err.message || "Не удалось загрузить треки");
      } finally {
        setLoading(false);
      }
      return;
    }

    try {
      const data = await getTracks({ q: cleanQ, genre: cleanGenre, artist: cleanArtist });
      setTracks(data);
    } catch (err) {
      setError(err.message || "Не удалось загрузить треки");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    runSearch({ q: "rock" });
  }, [runSearch]);

  function handleChipSelect(genre) {
    setActiveGenre(genre);
    if (genre === "Все") {
      runSearch({ q: "music" });
    } else {
      runSearch({ genre: genre.toLowerCase() });
    }
  }

  function handleTrackChange(trackId, patch) {
    setTracks((prev) =>
      prev.map((t) => (t.id === trackId ? { ...t, ...patch } : t))
    );
  }

  return (
    <section className="search-page">
      <h1 className="page-title">Поиск музыки в каталоге Jamendo</h1>
      <UserInfo />
      <SearchBar onSearch={(params) => { setActiveGenre("Все"); runSearch(params); }} />
      <GenreFilter genres={GENRES} activeGenre={activeGenre} onSelect={handleChipSelect} />

      {loading && <p className="search-page__status">Загрузка треков...</p>}
      {!loading && error && (
        <p className="search-page__status search-page__status--error">{error}</p>
      )}
      {!loading && !error && tracks.length === 0 && (
        <p className="search-page__status">Треков пока нет</p>
      )}
      {!loading && !error && tracks.length > 0 && (
        <TrackGrid tracks={tracks} onTrackChange={handleTrackChange} />
      )}
    </section>
  );
}
