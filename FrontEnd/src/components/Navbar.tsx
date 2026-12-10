import { NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Navbar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  function handleLogout() {
    logout();
    navigate('/login');
  }

  const linkClass = ({ isActive }: { isActive: boolean }) =>
    `px-3 py-2 rounded-md text-sm font-medium transition-colors ${
      isActive ? 'bg-brand-600 text-white' : 'text-slate-600 hover:bg-slate-100'
    }`;

  return (
    <header className="bg-white border-b border-slate-200 sticky top-0 z-10">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex h-16 items-center justify-between">
          <div className="flex items-center gap-6">
            <span className="text-lg font-bold text-brand-600">📦 Gestión de Pedidos</span>
            <nav className="hidden sm:flex gap-1">
              <NavLink to="/pedidos" className={linkClass}>
                Pedidos
              </NavLink>
              <NavLink to="/pedidos/nuevo" className={linkClass}>
                Nuevo Pedido
              </NavLink>
            </nav>
          </div>

          <div className="flex items-center gap-4">
            {user && (
              <span className="hidden sm:block text-sm text-slate-500">
                {user.nombre} <span className="text-slate-300">·</span>{' '}
                <span className="uppercase text-xs font-semibold text-brand-600">{user.rol}</span>
              </span>
            )}
            <button
              onClick={handleLogout}
              className="text-sm font-medium text-slate-600 hover:text-red-600 transition-colors"
            >
              Cerrar sesión
            </button>
          </div>
        </div>
        <nav className="flex sm:hidden gap-1 pb-2">
          <NavLink to="/pedidos" className={linkClass}>
            Pedidos
          </NavLink>
          <NavLink to="/pedidos/nuevo" className={linkClass}>
            Nuevo Pedido
          </NavLink>
        </nav>
      </div>
    </header>
  );
}
