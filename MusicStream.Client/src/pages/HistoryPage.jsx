import { useEffect, useState } from 'react';
import { ajax, ApiError } from '../api/ajaxClient';

export default function HistoryPage({ onPlay }) {
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const controller = new AbortController();
    setError('');
    setLoading(true);
    ajax.get('/api/history', controller.signal)
      .then((data) => {
        setError('');
        setItems(data);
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

  return (
    <section className="page">
      <h1>История прослушиваний</h1>
      {loading && <div className="status-box" role="status" aria-live="polite">Загрузка истории...</div>}
      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {!loading && !error && items.length === 0 && (
        <div className="status-box" role="status">История прослушиваний пуста.</div>
      )}

      <div className="history-list">
        {items.map((item) => (
          <div key={item.id} className="card history-item">
            <div>
              <strong>{item.track.title}</strong> — {item.track.artist}
              <div className="muted">
                {new Date(item.listenedAt).toLocaleString('ru-RU')} ·{' '}
                {item.isFullPlay ? 'Дослушан полностью' : 'Воспроизведение начато'}
              </div>
            </div>
            <button
              type="button"
              className="btn btn-primary"
              onClick={() => onPlay(item.track)}
              aria-label={`Слушать "${item.track.title}" снова`}
            >
              Слушать снова
            </button>
          </div>
        ))}
      </div>
    </section>
  );
}