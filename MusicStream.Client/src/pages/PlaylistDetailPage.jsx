import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ajax, ApiError } from '../api/ajaxClient';
import TrackCard from '../components/TrackCard';

export default function PlaylistDetailPage({ onPlay, currentTrack }) {
  const { id } = useParams();
  const [playlist, setPlaylist] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const loadDetail = async () => {
    setLoading(true);
    setError('');
    try {
      const data = await ajax.get(`/api/playlists/${id}`);
      setPlaylist(data);
    } catch (err) {
      if (!(err instanceof ApiError && err.status === 401)) {
        setError(err.message);
      }
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadDetail();
  }, [id]);

  const handleRemoveTrack = async (trackId) => {
    setError('');
    try {
      await ajax.delete(`/api/playlists/${id}/tracks/${trackId}`);
      await loadDetail();
    } catch (err) {
      if (!(err instanceof ApiError && err.status === 401)) {
        setError(err.message);
      }
    }
  };

  if (loading) return <div className="status-box" role="status" aria-live="polite">Загрузка треков плейлиста...</div>;
  if (error) return <div className="alert alert-error" role="alert">{error}</div>;
  if (!playlist) return null;

  return (
    <section className="page">
      <Link to="/playlists" className="back-link">← Назад к плейлистам</Link>
      <h1>{playlist.name}</h1>
      {playlist.description && <p className="muted">{playlist.description}</p>}

      {playlist.tracks.length === 0 ? (
        <div className="status-box" role="status">В этом плейлисте пока нет треков.</div>
      ) : (
        <div className="track-grid">
          {playlist.tracks.map((track) => (
            <TrackCard
              key={track.id}
              track={track}
              onPlay={onPlay}
              isPlaying={currentTrack?.id === track.id}
              onRemoveFromPlaylist={handleRemoveTrack}
            />
          ))}
        </div>
      )}
    </section>
  );
}