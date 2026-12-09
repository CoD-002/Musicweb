import { useEffect, useRef, useState } from 'react';
import { ajax } from '../api/ajaxClient';
import TrackCard from '../components/TrackCard';

export default function SearchPage({ onPlay, currentTrack }) {
  const [query, setQuery] = useState('');
  const [genre, setGenre] = useState('');
  const [artist, setArtist] = useState('');
  const [tracks, setTracks] = useState([]);
  const [playlists, setPlaylists] = useState([]);
  const [loading, setLoading] = useState(false);
  const [searched, setSearched] = useState(false);
  const [validationError, setValidationError] = useState('');
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const searchSeq = useRef(0);
  const likePending = useRef(new Set());

  useEffect(() => {
    const controller = new AbortController();
    ajax.get('/api/playlists', controller.signal)
      .then(setPlaylists)
      .catch(() => {});
    return () => controller.abort();
  }, []);

  const handleSearch = async (e) => {
    e.preventDefault();
    setValidationError('');
    setError('');
    setNotice('');

    const q = query.trim();
    const g = genre.trim();
    const a = artist.trim();

    if (!q && !g && !a) {
      setValidationError('Введите не менее 2 символов для поиска или выберите жанр / исполнителя');
      return;
    }

    if (q && q.length < 2) {
      setValidationError('Введите не менее 2 символов для поиска');
      return;
    }

    const seq = ++searchSeq.current;
    setLoading(true);
    setSearched(true);
    try {
      const params = new URLSearchParams();
      if (q) params.set('q', q);
      if (g) params.set('genre', g);
      if (a) params.set('artist', a);

      const data = await ajax.get(`/api/tracks/search?${params.toString()}`);

      if (seq === searchSeq.current) {
        setTracks(Array.isArray(data) ? data : []);
        setLoading(false);
      }
    } catch (err) {
      if (seq === searchSeq.current) {
        setError(err.message);
        setTracks([]);
        setLoading(false);
      }
    }
  };

  const handleToggleLike = async (track) => {
    setError('');
    setNotice('');

    if (likePending.current.has(track.id)) return;
    likePending.current.add(track.id);

    const previous = tracks;
    setTracks((prev) =>
      prev.map((t) => (t.id === track.id ? { ...t, isLiked: !t.isLiked } : t))
    );

    try {
      if (track.isLiked) {
        await ajax.delete(`/api/tracks/${track.id}/like`);
      } else {
        await ajax.post(`/api/tracks/${track.id}/like`, {});
      }
    } catch (err) {
      setTracks(previous);
      setError(err.message);
    } finally {
      likePending.current.delete(track.id);
    }
  };

  const handleAddToPlaylist = async (playlistId, trackId) => {
    setError('');
    setNotice('');
    try {
      const res = await ajax.post(`/api/playlists/${playlistId}/tracks`, { trackId });
      setNotice(res.message || 'Трек добавлен в плейлист');
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <section className="page">
      <h1>Поиск музыки в каталоге Jamendo</h1>
      <form className="search-form" onSubmit={handleSearch} noValidate>
        <input
          type="text"
          placeholder="Название трека (минимум 2 символа)..."
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          aria-label="Поисковый запрос"
        />
        <select value={genre} onChange={(e) => setGenre(e.target.value)} aria-label="Жанр">
          <option value="">Все жанры</option>
          <option value="rock">Rock</option>
          <option value="pop">Pop</option>
          <option value="electronic">Electronic</option>
          <option value="jazz">Jazz</option>
          <option value="hiphop">Hip-Hop</option>
          <option value="ambient">Ambient</option>
        </select>
        <input
          type="text"
          placeholder="Исполнитель (необязательно)"
          value={artist}
          onChange={(e) => setArtist(e.target.value)}
          aria-label="Фильтр по исполнителю"
        />
        <button type="submit" className="btn btn-primary" disabled={loading}>
          {loading ? 'Поиск...' : 'Найти'}
        </button>
      </form>

      {validationError && <div className="alert alert-warning" role="alert">{validationError}</div>}
      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {notice && <div className="alert alert-success" role="status">{notice}</div>}

      {loading && <div className="status-box" role="status" aria-live="polite">Загрузка треков из каталога...</div>}

      {!loading && !searched && !error && (
        <div className="status-box" role="status">Введите название трека (от 2 символов) или выберите жанр/исполнителя и нажмите «Найти».</div>
      )}

      {!loading && searched && !error && tracks.length === 0 && (
        <div className="status-box" role="status">По вашему запросу треки не найдены.</div>
      )}

      <div className="track-grid">
        {tracks.map((track) => (
          <TrackCard
            key={track.id}
            track={track}
            onPlay={onPlay}
            isPlaying={currentTrack?.id === track.id}
            onToggleLike={handleToggleLike}
            playlists={playlists}
            onAddToPlaylist={handleAddToPlaylist}
          />
        ))}
      </div>
    </section>
  );
}
