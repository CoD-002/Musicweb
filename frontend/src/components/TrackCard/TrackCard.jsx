import { useContext, useState } from "react";
import { AuthContext } from "../../context/AuthContext";
import { PlayerContext } from "../../context/PlayerContext";
import { likeTrack, unlikeTrack } from "../../api/tracks";
import { addTrackToPlaylist } from "../../api/playlists";
import "./TrackCard.css";

export default function TrackCard({ track, onTrackChange }) {
  const { user, playlists, refreshPlaylists } = useContext(AuthContext);
  const { currentTrack, isPlaying, playTrack } = useContext(PlayerContext);
  const [liked, setLiked] = useState(Boolean(track.isLiked));
  const [notice, setNotice] = useState("");
  const [busy, setBusy] = useState(false);

  const isThisPlaying = currentTrack?.id === track.id && isPlaying;
  const isThisSelected = currentTrack?.id === track.id;

  async function handleLikeClick() {
    if (!user) {
      setNotice("Войдите в аккаунт, чтобы ставить лайки");
      return;
    }
    setBusy(true);
    setNotice("");
    try {
      if (liked) {
        await unlikeTrack(track.id);
        setLiked(false);
        onTrackChange?.(track.id, { isLiked: false });
      } else {
        await likeTrack(track.id);
        setLiked(true);
        onTrackChange?.(track.id, { isLiked: true });
      }
    } catch (err) {
      setNotice(err.message);
    } finally {
      setBusy(false);
    }
  }

  async function handlePlaylistSelect(e) {
    const playlistId = Number(e.target.value);
    e.target.value = "";
    if (!playlistId) return;
    if (!user) {
      setNotice("Войдите в аккаунт для работы с плейлистами");
      return;
    }
    setNotice("");
    try {
      await addTrackToPlaylist(playlistId, track.id);
      await refreshPlaylists();
      setNotice("Трек добавлен в плейлист");
      setTimeout(() => setNotice(""), 2500);
    } catch (err) {
      setNotice(err.message);
    }
  }

  return (
    <article className={`track-card${isThisSelected ? " track-card--playing" : ""}`}>
      <div className="track-card__cover">
        {track.coverUrl ? (
          <img
            src={track.coverUrl}
            alt={track.title}
            style={{ width: "100%", height: "100%", objectFit: "cover", borderRadius: "12px" }}
          />
        ) : (
          <span className="track-card__note" aria-hidden="true">♪</span>
        )}
        <span className="track-card__duration">{track.duration}</span>
        {isThisSelected && (
          <span className="track-card__status">{isThisPlaying ? "Играет" : "Пауза"}</span>
        )}
      </div>

      <div className="track-card__body">
        <h3 className="track-card__title">{track.title}</h3>
        <p className="track-card__artist">{track.artist}</p>
        <span className="track-card__genre">{track.genre || "Music"}</span>
      </div>

      {notice && (
        <p style={{ margin: 0, fontSize: "0.82rem", color: "#059669", fontWeight: 600 }}>
          {notice}
        </p>
      )}

      <div className="track-card__actions">
        <button
          type="button"
          className="track-card__btn track-card__btn--play"
          onClick={() => playTrack(track)}
        >
          {isThisPlaying ? "❚❚ Пауза" : "▶ Слушать"}
        </button>

        <button
          type="button"
          disabled={busy}
          onClick={handleLikeClick}
          className={`track-card__btn${liked ? " track-card__btn--liked" : " track-card__btn--like"}`}
        >
          {liked ? "♥ Нравится" : "♡ Лайк"}
        </button>

        <select
          className="track-card__select"
          aria-label={`Добавить ${track.title} в плейлист`}
          defaultValue=""
          onChange={handlePlaylistSelect}
        >
          <option value="">
            {user
              ? playlists.length > 0
                ? "+ В плейлист..."
                : "Нет плейлистов"
              : "+ В плейлист (вход)"}
          </option>
          {playlists.map((pl) => (
            <option key={pl.id} value={pl.id}>
              {pl.name}
            </option>
          ))}
        </select>
      </div>
    </article>
  );
}
