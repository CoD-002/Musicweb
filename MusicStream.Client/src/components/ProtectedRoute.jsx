import { Navigate, useLocation } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function ProtectedRoute({ children, requiredRole }) {
  const { user, loading } = useAuth();
  const location = useLocation();

  if (loading) return <div className="status-box" role="status" aria-live="polite">Загрузка профиля...</div>;
  if (!user) return <Navigate to="/login" replace state={{ from: location }} />;

  if (requiredRole && user.role !== requiredRole) {
    return (
      <div className="alert alert-error" role="alert">
        Доступ запрещён (403): требуются права роли {requiredRole}.
      </div>
    );
  }

  return children;
}