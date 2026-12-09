import "./PlaylistsPage.css";

const SAMPLE_PLAYLISTS = [
  {
    id: 1,
    name: "Ночной драйв",
    description: "Электроника и синтвейв для вечерних поездок",
    trackCount: 12,
    duration: "42 мин",
  },
  {
    id: 2,
    name: "Фокус и код",
    description: "Спокойный эмбиент и инструментальный джаз",
    trackCount: 18,
    duration: "1 ч 08 мин",
  },
  {
    id: 3,
    name: "Инди-рок коллекция",
    description: "Любимые гитарные треки из каталога Jamendo",
    trackCount: 9,
    duration: "31 мин",
  },
];

export default function PlaylistsPage() {
  return (
    <section className="playlists-page">
      <div className="playlists-page__header">
        <h1 className="playlists-page__title">Мои плейлисты</h1>
        <button type="button" className="playlists-page__create-btn">
          + Создать плейлист
        </button>
      </div>
      <div className="playlists-grid">
        {SAMPLE_PLAYLISTS.map((playlist) => (
          <article key={playlist.id} className="playlist-card">
            <div className="playlist-card__cover">♫</div>
            <h2 className="playlist-card__name">{playlist.name}</h2>
            <p className="playlist-card__desc">{playlist.description}</p>
            <div className="playlist-card__meta">
              <span>{playlist.trackCount} треков</span>
              <span>{playlist.duration}</span>
            </div>
          </article>
        ))}
      </div>
    </section>
  );
}
