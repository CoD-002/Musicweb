import { useContext, useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { AuthContext } from "../../context/AuthContext";
import { PlayerContext } from "../../context/PlayerContext";
import {
  createPlaylist,
  deletePlaylist,
  getPlaylistDetail,
  removeTrackFromPlaylist,
} from "../../api/playlists";
import "./PlaylistsPage.css";

export default function PlaylistsPage() {
  const { user, playlists, refreshPlaylists } = useContext(AuthContext);
  const { playTrack } = useContext(PlayerContext);

  const [name, setName] = useState("");
  const [description, setDescription] = useState("");
  const [error, setError] = useState("");
  const [selectedPlaylist, setSelectedPlaylist] = useState(null);
  const [loadingDetail, setLoadingDetail] = useState(false);

  useEffect(() => {
    if (user) {
      refreshPlaylists();
    } else {
      setSelectedPlaylist(null);
    }
  }, [user, refreshPlaylists]);

  async function handleCreate(e) {
    e.preventDefault();
    setError("");
    if (!name.trim()) {
      setError("Введите название плейлиста");
      return;
    }
    try {
      await createPlaylist({ name: name.trim(), description: description.trim() || null });
      setName("");
      setDescription("");
      await refreshPlaylists();
    } catch (err) {
      setError(err.message);
    }
  }

  async function handleOpen(playlistId) {
    setLoadingDetail(true);
    setError("");
    try {
      const detail = await getPlaylistDetail(playlistId);
      setSelectedPlaylist(detail);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoadingDetail(false);
    }
  }

  async function handleDeletePlaylist(playlistId) {
    setError("");
    try {
      await deletePlaylist(playlistId);
      if (selectedPlaylist?.id === playlistId) {
        setSelectedPlaylist(null);
      }
      await refreshPlaylists();
    } catch (err) {
      setError(err.message);
    }
  }

  async function handleRemoveTrack(playlistId, trackId) {
    setError("");
    try {
      await removeTrackFromPlaylist(playlistId, trackId);
      await handleOpen(playlistId);
      await refreshPlaylists();
    } catch (err) {
      setError(err.message);
    }
  }

  if (!user) {
    return (
      <section className="playlists-page">
        <h1 className="playlists-page__title">Мои плейлисты</h1>
        <p className="search-page__status">
          Чтобы создавать плейлисты и добавлять в них треки,{" "}
          <Link to="/user" style={{ color: "#059669", fontWeight: 700 }}>войдите в аккаунт</Link>.
        </p>
      </section>
    );
  }

  return (
    <section className="playlists-page">
      <div className="playlists-page__header">
        <h1 className="playlists-page__title">Мои плейлисты</h1>
      </div>

      <form className="search-bar" onSubmit={handleCreate} style={{ gridTemplateColumns: "1.4fr 2fr auto" }}>
        <input
          type="text"
          className="search-bar__input"
          placeholder="Название плейлиста..."
          value={name}
          onChange={(e) => setName(e.target.value)}
        />
        <input
          type="text"
          className="search-bar__input"
          placeholder="Описание (необязательно)..."
          value={description}
          onChange={(e) => setDescription(e.target.value)}
        />
        <button type="submit" className="playlists-page__create-btn">
          + Создать плейлист
        </button>
      </form>

      {error && <p className="search-page__status search-page__status--error">{error}</p>}

      {playlists.length === 0 ? (
        <p className="search-page__status">У вас пока нет плейлистов. Создайте первый выше!</p>
      ) : (
        <div className="playlists-grid">
          {playlists.map((playlist) => (
            <article key={playlist.id} className="playlist-card">
              <div className="playlist-card__cover">♫</div>
              <h2 className="playlist-card__name">{playlist.name}</h2>
              <p className="playlist-card__desc">{playlist.description || "Без описания"}</p>
              <div className="playlist-card__meta">
                <span>{playlist.trackCount} треков</span>
                <div style={{ display: "flex", gap: "8px" }}>
                  <button
                    type="button"
                    className="track-card__btn track-card__btn--play"
                    onClick={() => handleOpen(playlist.id)}
                  >
                    Открыть
                  </button>
                  <button
                    type="button"
                    className="track-card__btn track-card__btn--like"
                    onClick={() => handleDeletePlaylist(playlist.id)}
                  >
                    Удалить
                  </button>
                </div>
              </div>
            </article>
          ))}
        </div>
      )}

      {loadingDetail && <p className="search-page__status">Загрузка треков плейлиста...</p>}

      {!loadingDetail && selectedPlaylist && (
        <div style={{ marginTop: "24px" }}>
          <h2 className="playlists-page__title" style={{ fontSize: "1.3rem", marginBottom: "12px" }}>
            Треки плейлиста «{selectedPlaylist.name}»
          </h2>
          {selectedPlaylist.tracks.length === 0 ? (
            <p className="search-page__status">В этом плейлисте пока нет треков. Добавьте их на странице «Поиск».</p>
          ) : (
            <ul className="history-list">
              {selectedPlaylist.tracks.map((track) => (
                <li key={track.id} className="history-item">
                  <div className="history-item__main">
                    <span className="history-item__title">{track.title}</span>
                    <span className="history-item__artist">{track.artist} · {track.genre}</span>
                  </div>
                  <div className="history-item__meta">
                    <span>{track.duration}</span>
                    <button
                      type="button"
                      className="track-card__btn track-card__btn--play"
                      onClick={() => playTrack(track)}
                    >
                      ▶ Слушать
                    </button>
                    <button
                      type="button"
                      className="track-card__btn track-card__btn--like"
                      onClick={() => handleRemoveTrack(selectedPlaylist.id, track.id)}
                    >
                      Убрать
                    </button>
                  </div>
                </li>
              ))}
            </ul>
          )}
        </div>
      )}
    </section>
  );
}
