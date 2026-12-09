export default function TrackCard({
  track,
  onPlay,
  isPlaying = false,
  onToggleLike,
  playlists = [],
  onAddToPlaylist,
  onRemoveFromPlaylist
}) {
  const formatDuration = (sec) => {
    const m = Math.floor((sec || 0) / 60);
    const s = String((sec || 0) % 60).padStart(2, '0');
    return `${m}:${s}`;
  };

  const hasAudio = Boolean(track.audioUrl);

  return (
    <article className={`track-card${isPlaying ? ' is-playing' : ''}`}>
      <div className="track-cover-wrap">
        {track.coverUrl ? (
          <img src={track.coverUrl} alt={track.title} className="track-cover" />
        ) : (
          <div className="track-cover placeholder" aria-hidden="true">♪</div>
        )}
      </div>
      <div className="track-meta">
        <h3 className="track-title">{track.title}</h3>
        <p className="track-artist">{track.artist}</p>
        <p className="track-info">{track.genre} · {formatDuration(track.duration)}</p>
      </div>
      <div className="track-actions">
        <button
          type="button"
          className="btn btn-primary"
          onClick={() => onPlay(track)}
          disabled={!hasAudio}
          aria-label={`Слушать "${track.title}" от ${track.artist}`}
        >
          {!hasAudio ? 'Аудио недоступно' : isPlaying ? '▶ В плеере' : '▶ Слушать'}
        </button>
        {onToggleLike && (
          <button
            type="button"
            className={`btn ${track.isLiked ? 'btn-liked' : 'btn-secondary'}`}
            onClick={() => onToggleLike(track)}
            aria-pressed={track.isLiked}
            aria-label={track.isLiked ? `Убрать "${track.title}" из избранного` : `Добавить "${track.title}" в избранное`}
          >
            {track.isLiked ? '♥ Нравится' : '♡ Лайк'}
          </button>
        )}
        {onAddToPlaylist && (
          <div className="playlist-select-wrap">
            <label htmlFor={`playlist-select-${track.id}`} className="visually-hidden">
              Добавить "{track.title}" в плейлист
            </label>
            <select
              id={`playlist-select-${track.id}`}
              defaultValue=""
              disabled={playlists.length === 0}
              onChange={(e) => {
                if (e.target.value) {
                  onAddToPlaylist(Number(e.target.value), track.id);
                  e.target.value = '';
                }
              }}
              className="playlist-select"
            >
              <option value="">
                {playlists.length === 0 ? 'Нет плейлистов' : '+ В плейлист...'}
              </option>
              {playlists.map((p) => (
                <option key={p.id} value={p.id}>{p.name}</option>
              ))}
            </select>
          </div>
        )}
        {onRemoveFromPlaylist && (
          <button
            type="button"
            className="btn btn-danger"
            onClick={() => onRemoveFromPlaylist(track.id)}
            aria-label={`Удалить "${track.title}" из плейлиста`}
          >
            Удалить
          </button>
        )}
      </div>
    </article>
  );
}