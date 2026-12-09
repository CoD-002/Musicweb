import { useContext } from "react";
import { PlayerContext } from "../../context/PlayerContext";
import { formatDuration } from "../../api/client";
import "./AudioPlayer.css";

export default function AudioPlayer() {
  const {
    currentTrack,
    isPlaying,
    currentTime,
    duration,
    volume,
    togglePlay,
    seek,
    setVolume,
  } = useContext(PlayerContext);

  const totalSec = duration || currentTrack?.durationSeconds || 0;
  const maxVal = totalSec > 0 ? totalSec : 1;

  return (
    <footer className="audio-player" aria-label="Веб-плеер">
      <div className="audio-player__track">
        <div className="audio-player__cover" aria-hidden="true">♪</div>
        <div>
          <div className="audio-player__title">
            {currentTrack ? currentTrack.title : "Выберите трек для прослушивания"}
          </div>
          <div className="audio-player__meta">
            {currentTrack ? `${currentTrack.artist} · ${currentTrack.genre}` : "Нажмите «Слушать» на любой карточке"}
          </div>
        </div>
      </div>

      <div className="audio-player__controls">
        <button
          type="button"
          className="audio-player__play"
          onClick={togglePlay}
          disabled={!currentTrack}
          aria-label={isPlaying ? "Пауза" : "Воспроизвести"}
        >
          {isPlaying ? "❚❚" : "▶"}
        </button>
        <span className="audio-player__time">{formatDuration(Math.floor(currentTime))}</span>
        <input
          type="range"
          min={0}
          max={maxVal}
          value={Math.min(currentTime, maxVal)}
          disabled={!currentTrack}
          onChange={(e) => seek(Number(e.target.value))}
          aria-label="Перемотка трека"
          style={{ flex: 1, accentColor: "#10b981", cursor: currentTrack ? "pointer" : "default" }}
        />
        <span className="audio-player__time">
          {currentTrack ? formatDuration(Math.floor(totalSec)) : "0:00"}
        </span>
      </div>

      <div className="audio-player__volume">
        <span>🔊</span>
        <input
          type="range"
          min={0}
          max={1}
          step={0.05}
          value={volume}
          onChange={(e) => setVolume(Number(e.target.value))}
          aria-label="Громкость"
          style={{ width: "86px", accentColor: "#10b981", cursor: "pointer" }}
        />
      </div>
    </footer>
  );
}
