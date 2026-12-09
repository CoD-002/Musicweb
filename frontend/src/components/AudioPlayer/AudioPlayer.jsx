import "./AudioPlayer.css";

export default function AudioPlayer({ title, artist, genre, duration }) {
  return (
    <footer className="audio-player" aria-label="Веб-плеер">
      <div className="audio-player__track">
        <div className="audio-player__cover" aria-hidden="true">♪</div>
        <div>
          <div className="audio-player__title">{title}</div>
          <div className="audio-player__meta">{artist} · {genre}</div>
        </div>
      </div>

      <div className="audio-player__controls">
        <button type="button" className="audio-player__play" aria-label="Пауза">❚❚</button>
        <span className="audio-player__time">1:12</span>
        <div className="audio-player__progress">
          <div className="audio-player__progress-fill" />
        </div>
        <span className="audio-player__time">{duration}</span>
      </div>

      <div className="audio-player__volume">
        <span>🔊</span>
        <div className="audio-player__volume-bar">
          <div className="audio-player__volume-fill" />
        </div>
      </div>
    </footer>
  );
}
