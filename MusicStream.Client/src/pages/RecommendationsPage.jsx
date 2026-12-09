import { useEffect, useState } from 'react';
import { ajax, ApiError } from '../api/ajaxClient';
import TrackCard from '../components/TrackCard';

export default function RecommendationsPage({ onPlay, currentTrack }) {
  const [tracks, setTracks] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const controller = new AbortController();
    setError('');
    setLoading(true);
    ajax.get('/api/tracks/recommendations', controller.signal)
      .then((data) => {
        setError('');
        setTracks(data);
      })
      .catch((err) => {
        if (controller.signal.aborted) return;
        if (!(err instanceof ApiError && err.status === 401)) {
          setError(err.message);
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      });
    return () => controller.abort();
  }, []);

  const handleLike = async (track) => {
    try {
      await ajax.post(`/api/tracks/${track.id}/like`, {});
      setTracks((prev) => prev.filter((t) => t.id !== track.id));
    } catch (err) {
      if (!(err instanceof ApiError && err.status === 401)) {
        setError(err.message);
      }
    }
  };

  return (
    <section className="page">
      <h1>Персональные рекомендации</h1>
      {loading && <div className="status-box" role="status" aria-live="polite">Подбор треков...</div>}
      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {!loading && !error && tracks.length === 0 && (
        <div className="status-box" role="status">
          Поставьте лайки понравившимся трекам, чтобы система подобрала рекомендации по жанрам.
        </div>
      )}
      <div className="track-grid">
        {tracks.map((track) => (
          <TrackCard
            key={track.id}
            track={track}
            onPlay={onPlay}
            isPlaying={currentTrack?.id === track.id}
            onToggleLike={handleLike}
          />
        ))}
      </div>
    </section>
  );
}