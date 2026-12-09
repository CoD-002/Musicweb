import { useEffect, useState } from 'react';
import { ajax, ApiError } from '../api/ajaxClient';

export default function AdminPage() {
  const [users, setUsers] = useState([]);
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const loadData = async () => {
    setLoading(true);
    setError('');
    try {
      const [usersData, statsData] = await Promise.all([
        ajax.get('/api/admin/users'),
        ajax.get('/api/admin/stats')
      ]);
      setUsers(usersData);
      setStats(statsData);
    } catch (err) {
      if (err instanceof ApiError && err.status === 403) {
        setError('Доступ запрещён: требуется роль администратора');
      } else {
        setError(err.message);
      }
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const toggleBlock = async (user) => {
    setError('');
    try {
      await ajax.put(`/api/admin/users/${user.id}/block`, { isBlocked: !user.isBlocked });
      await loadData();
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <section className="page">
      <h1>Панель администратора</h1>
      {loading && <div className="status-box" role="status" aria-live="polite">Загрузка данных администратора...</div>}
      {error && <div className="alert alert-error" role="alert">{error}</div>}

      {stats && (
        <div className="stats-grid">
          <div className="card stat-box"><span>Пользователей</span><strong>{stats.users}</strong></div>
          <div className="card stat-box"><span>Треков в кэше</span><strong>{stats.tracksCached}</strong></div>
          <div className="card stat-box"><span>Плейлистов</span><strong>{stats.playlists}</strong></div>
          <div className="card stat-box"><span>Прослушиваний</span><strong>{stats.listens}</strong></div>
          <div className="card stat-box"><span>Лайков</span><strong>{stats.likes}</strong></div>
          <div className="card stat-box"><span>Полных прослушиваний</span><strong>{stats.fullPlays}</strong></div>
          <div className="card stat-box"><span>Запросов Jamendo API</span><strong>{stats.externalApiRequests}</strong></div>
          <div className="card stat-box"><span>Попаданий в кэш</span><strong>{stats.cacheHits}</strong></div>
        </div>
      )}

      <div className="card table-wrap">
        <h2>Пользователи</h2>
        <table className="data-table">
          <thead>
            <tr>
              <th scope="col">ID</th>
              <th scope="col">Логин</th>
              <th scope="col">Email</th>
              <th scope="col">Роль</th>
              <th scope="col">Статус</th>
              <th scope="col">Действие</th>
            </tr>
          </thead>
          <tbody>
            {users.map((u) => (
              <tr key={u.id}>
                <td>{u.id}</td>
                <td>{u.userName}</td>
                <td>{u.email}</td>
                <td>{u.role}</td>
                <td>{u.isBlocked ? 'Заблокирован' : 'Активен'}</td>
                <td>
                  {u.role !== 'Admin' && (
                    <button
                      type="button"
                      className={`btn ${u.isBlocked ? 'btn-primary' : 'btn-danger'}`}
                      onClick={() => toggleBlock(u)}
                    >
                      {u.isBlocked ? 'Разблокировать' : 'Заблокировать'}
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  );
}