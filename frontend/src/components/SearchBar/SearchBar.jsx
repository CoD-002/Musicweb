import { useState } from "react";
import "./SearchBar.css";

export default function SearchBar({ initialQuery = "", initialGenre = "", initialArtist = "", onSearch }) {
  const [q, setQ] = useState(initialQuery);
  const [genre, setGenre] = useState(initialGenre);
  const [artist, setArtist] = useState(initialArtist);

  function handleSubmit(e) {
    e.preventDefault();
    onSearch?.({ q, genre, artist });
  }

  return (
    <form className="search-bar" onSubmit={handleSubmit}>
      <input
        type="text"
        className="search-bar__input"
        placeholder="Название трека..."
        aria-label="Название трека"
        value={q}
        onChange={(e) => setQ(e.target.value)}
      />
      <select
        className="search-bar__select"
        aria-label="Жанр"
        value={genre}
        onChange={(e) => setGenre(e.target.value)}
      >
        <option value="">Все жанры</option>
        <option value="rock">Rock</option>
        <option value="pop">Pop</option>
        <option value="electronic">Electronic</option>
        <option value="jazz">Jazz</option>
        <option value="ambient">Ambient</option>
      </select>
      <input
        type="text"
        className="search-bar__input"
        placeholder="Исполнитель..."
        aria-label="Исполнитель"
        value={artist}
        onChange={(e) => setArtist(e.target.value)}
      />
      <button type="submit" className="search-bar__button">
        Найти
      </button>
    </form>
  );
}
