import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { ajax } from '../api/ajaxClient';

export default function PlaylistsPage() {
  const [playlists, setPlaylists] = useState([]);
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [editingId, setEditingId] = useState(null);
  const [editName, setEditName] = useState('');
  const [editDescription, setEditDescription] = useState('');
  const [loading, setLoading] = useState(true);
  const [creating, setCreating] = useState(false);
  const [renamingId, setRenamingId] = useState(null);
  const [deletingId, setDeletingId] = useState(null);
  const [validationError, setValidationError] = useState('');
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');

  const loadPlaylists = async () => {
    setLoading(true);
    try {
      const data = await ajax.get('/api/playlists');
      setPlaylists(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadPlaylists();
  }, []);

  const handleCreate = async (e) => {
    e.preventDefault();
    setValidationError('');
    setError('');
    setNotice('');

    if (!name.trim()) {
      setValidationError('Название обязательно');
      return;
    }

    setCreating(true);
    try {
      await ajax.post('/api/playlists', {
        name: name.trim(),
        description: description.trim() || null
      });
      setName('');
      setDescription('');
      setNotice('Плейлист создан');
      await loadPlaylists();
    } catch (err) {
      setError(err.message);
    } finally {
      setCreating(false);
    }
  };

  const handleRename = async (id) => {
    setError('');
    setNotice('');
    if (!editName.trim()) {
      setError('Новое название не может быть пустым');
      return;
    }

    setRenamingId(id);
    try {
      await ajax.put(`/api/playlists/${id}`, {
        name: editName.trim(),
        description: editDescription.trim() || null
      });
      setEditingId(null);
      setNotice('Плейлист обновлён');
      await loadPlaylists();
    } catch (err) {
      setError(err.message);
    } finally {
      setRenamingId(null);
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm('Удалить этот плейлист?')) return;

    setError('');
    setNotice('');
    setDeletingId(id);
    try {
      await ajax.delete(`/api/playlists/${id}`);
      setNotice('Плейлист удалён');
      await loadPlaylists();
    } catch (err) {
      setError(err.message);
    } finally {
      setDeletingId(null);
    }
  };

  const startEdit = (p) => {
    setEditingId(p.id);
    setEditName(p.name);
    setEditDescription(p.description || '');
  };

  return (
    <section className="page">
      <h1>Мои плейлисты</h1>

      <form className="card form-inline" onSubmit={handleCreate} noValidate>
        <input
          type="text"
          placeholder="Название плейлиста"
          value={name}
          onChange={(e) => setName(e.target.value)}
          disabled={creating}
          aria-label="Название плейлиста"
        />
        <input
          type="text"
          placeholder="Описание (необязательно)"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          disabled={creating}
          aria-label="Описание плейлиста"
        />
        <button type="submit" className="btn btn-primary" disabled={creating}>
          {creating ? 'Создание...' : 'Создать'}
        </button>
      </form>

      {validationError && <div className="alert alert-warning" role="alert">{validationError}</div>}
      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {notice && <div className="alert alert-success" role="status">{notice}</div>}
      {loading && <div className="status-box" role="status" aria-live="polite">Загрузка плейлистов...</div>}

      {!loading && playlists.length === 0 && (
        <div className="status-box" role="status">У вас пока нет плейлистов. Создайте первый выше.</div>
      )}

      <div className="playlist-list">
        {playlists.map((p) => (
          <div key={p.id} className="card playlist-item">
            {editingId === p.id ? (
              <div className="form-inline">
                <input
                  type="text"
                  value={editName}
                  onChange={(e) => setEditName(e.target.value)}
                  disabled={renamingId === p.id}
                  aria-label="Новое название плейлиста"
                />
                <input
                  type="text"
                  value={editDescription}
                  onChange={(e) => setEditDescription(e.target.value)}
                  disabled={renamingId === p.id}
                  placeholder="Описание (необязательно)"
                  aria-label="Описание плейлиста"
                />
                <button
                  type="button"
                  className="btn btn-primary"
                  onClick={() => handleRename(p.id)}
                  disabled={renamingId === p.id}
                >
                  {renamingId === p.id ? 'Сохранение...' : 'Сохранить'}
                </button>
                <button
                  type="button"
                  className="btn btn-secondary"
                  onClick={() => setEditingId(null)}
                  disabled={renamingId === p.id}
                >
                  Отмена
                </button>
              </div>
            ) : (
              <>
                <div>
                  <Link to={`/playlists/${p.id}`} className="playlist-link">{p.name}</Link>
                  {p.description && <p className="muted">{p.description}</p>}
                  <span className="muted">Треков: {p.trackCount}</span>
                </div>
                <div className="row-actions">
                  <button
                    type="button"
                    className="btn btn-secondary"
                    onClick={() => startEdit(p)}
                    disabled={renamingId !== null || deletingId !== null}
                  >
                    Переименовать
                  </button>
                  <button
                    type="button"
                    className="btn btn-danger"
                    onClick={() => handleDelete(p.id)}
                    disabled={renamingId !== null || deletingId === p.id}
                  >
                    {deletingId === p.id ? 'Удаление...' : 'Удалить'}
                  </button>
                </div>
              </>
            )}
          </div>
        ))}
      </div>
    </section>
  );
}