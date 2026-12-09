import "./GenreFilter.css";

export default function GenreFilter({ genres, activeGenre }) {
  return (
    <div className="genre-filter" aria-label="Быстрый фильтр по жанрам">
      {genres.map((genre) => (
        <button
          key={genre}
          type="button"
          className={`genre-filter__chip${activeGenre === genre ? " genre-filter__chip--active" : ""}`}
        >
          {genre}
        </button>
      ))}
    </div>
  );
}
