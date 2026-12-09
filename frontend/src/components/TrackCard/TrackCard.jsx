import "./TrackCard.css";

export default function TrackCard({ title, artist, genre, duration, isPlaying, isLiked }) {
  return (
    <article className={`track-card${isPlaying ? " track-card--playing" : ""}`}>
      <div className="track-card__cover">
        <span className="track-card__note" aria-hidden="true">♪</span>
        <span className="track-card__duration">{duration}</span>
        {isPlaying && <span className="track-card__status">Играет</span>}
      </div>
      <div className="track-card__body">
        <h3 className="track-card__title">{title}</h3>
        <p className="track-card__artist">{artist}</p>
        <span className="track-card__genre">{genre}</span>
      </div>
      <div className="track-card__actions">
        <button type="button" className="track-card__btn track-card__btn--play">
          {isPlaying ? "▶ В плеере" : "▶ Слушать"}
        </button>
        <button
          type="button"
          className={`track-card__btn${isLiked ? " track-card__btn--liked" : " track-card__btn--like"}`}
        >
          {isLiked ? "♥ Нравится" : "♡ Лайк"}
        </button>
        <select className="track-card__select" aria-label={`Добавить ${title} в плейлист`} defaultValue="">
          <option value="">+ В плейлист...</option>
          <option value="1">Мой рок</option>
          <option value="2">Вечерний джаз</option>
        </select>
      </div>
    </article>
  );
}
