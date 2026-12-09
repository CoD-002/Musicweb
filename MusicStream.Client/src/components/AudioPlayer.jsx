import { useEffect, useRef, useState } from 'react';
import { ajax, ApiError } from '../api/ajaxClient';

export default function AudioPlayer({ currentTrack, onClose }) {
  const audioRef = useRef(null);
  const [audioError, setAudioError] = useState(null);

  useEffect(() => {
    const audio = audioRef.current;
    if (!currentTrack || !audio) return;

    setAudioError(null);

    if (!currentTrack.audioUrl) {
      setAudioError('У этого трека отсутствует ссылка на аудиопоток.');
      return;
    }

    audio.src = currentTrack.audioUrl;
    audio.load();

    const playPromise = audio.play();
    if (playPromise) {
      playPromise.catch((err) => {
        if (err.name !== 'AbortError') {
          setAudioError('Не удалось начать воспроизведение. Нажмите ▶ в плеере или проверьте доступность аудиопотока.');
        }
      });
    }

    let startRecorded = false;
    const recordStart = async () => {
      if (startRecorded) return;
      startRecorded = true;
      try {
        await ajax.post('/api/history', { trackId: currentTrack.id, isFullPlay: false });
      } catch (err) {
        if (!(err instanceof ApiError && err.status === 401)) {
          console.warn('Failed to record history start:', err);
        }
      }
    };
    recordStart();

    return () => {
      audio.pause();
      audio.removeAttribute('src');
      audio.load();
    };
  }, [currentTrack]);

  const handleEnded = async () => {
    if (!currentTrack) return;
    try {
      await ajax.post('/api/history', { trackId: currentTrack.id, isFullPlay: true });
    } catch (err) {
      if (!(err instanceof ApiError && err.status === 401)) {
        console.warn('Failed to record history end:', err);
      }
    }
  };

  const handleAudioError = (e) => {
    const audio = e.target;
    if (!audio.getAttribute('src')) return;
    if (audio.error) {
      switch (audio.error.code) {
        case MediaError.MEDIA_ERR_ABORTED:
          setAudioError('Воспроизведение прервано');
          break;
        case MediaError.MEDIA_ERR_NETWORK:
          setAudioError('Сетевая ошибка при загрузке аудио');
          break;
        case MediaError.MEDIA_ERR_DECODE:
          setAudioError('Не удалось декодировать аудиофайл');
          break;
        case MediaError.MEDIA_ERR_SRC_NOT_SUPPORTED:
          setAudioError('Формат аудио не поддерживается или ссылка недоступна');
          break;
        default:
          setAudioError('Ошибка воспроизведения');
      }
    }
  };

  if (!currentTrack) {
    return (
      <footer className="player-bar player-empty">
        <span>Выберите трек и нажмите «Слушать» для воспроизведения</span>
      </footer>
    );
  }

  return (
    <footer className="player-bar" aria-label="Аудиоплеер">
      {audioError && (
        <div className="alert alert-error" role="alert" style={{ position: 'absolute', bottom: '100%', left: '20px', right: '20px', zIndex: 40, marginBottom: '8px' }}>
          {audioError}
        </div>
      )}
      <div className="player-track">
        {currentTrack.coverUrl && (
          <img src={currentTrack.coverUrl} alt={currentTrack.title} className="player-cover" />
        )}
        <div>
          <div className="player-title">{currentTrack.title}</div>
          <div className="player-artist">{currentTrack.artist} · {currentTrack.genre}</div>
        </div>
      </div>
      <audio
        ref={audioRef}
        controls
        preload="auto"
        onPlay={() => setAudioError(null)}
        onCanPlay={() => setAudioError(null)}
        onEnded={handleEnded}
        onError={handleAudioError}
        className="player-audio"
      />
      {onClose && (
        <button
          type="button"
          className="btn btn-secondary player-close"
          onClick={onClose}
          aria-label="Закрыть плеер"
          title="Остановить и скрыть плеер"
        >
          ✕
        </button>
      )}
    </footer>
  );
}