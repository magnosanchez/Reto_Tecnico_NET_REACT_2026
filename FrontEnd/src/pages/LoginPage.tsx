import { useState, type FormEvent } from 'react';
import { Navigate, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function LoginPage() {
  const { login, isAuthenticated, loading } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const [email, setEmail] = useState('admin@pedido.com');
  const [password, setPassword] = useState('Password123!');
  const [formError, setFormError] = useState<string | null>(null);

  if (isAuthenticated) {
    const from = (location.state as { from?: string })?.from ?? '/pedidos';
    return <Navigate to={from} replace />;
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setFormError(null);
    try {
      await login({ email, password });
      navigate('/pedidos', { replace: true });
    } catch (err) {
      setFormError(err instanceof Error ? err.message : 'No se pudo iniciar sesión.');
    }
  }

  return (
    <div className="min-h-screen flex items-center justify-center bg-slate-50 px-4">
      <div className="w-full max-w-md">
        <div className="text-center mb-8">
          <div className="text-4xl mb-2">📦</div>
          <h1 className="text-2xl font-bold text-slate-800">Gestión de Pedidos</h1>
          <p className="text-slate-500 text-sm mt-1">Ingresa tus credenciales para continuar</p>
        </div>

        <form onSubmit={handleSubmit} className="bg-white shadow-sm rounded-xl border border-slate-200 p-6 space-y-4">
          {formError && (
            <div className="bg-red-50 text-red-700 text-sm rounded-md px-3 py-2 border border-red-100">
              {formError}
            </div>
          )}

          <div>
            <label htmlFor="email" className="block text-sm font-medium text-slate-700 mb-1">
              Correo electrónico
            </label>
            <input
              id="email"
              type="email"
              required
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-brand-500 focus:border-transparent"
              placeholder="tucorreo@ejemplo.com"
            />
          </div>

          <div>
            <label htmlFor="password" className="block text-sm font-medium text-slate-700 mb-1">
              Contraseña
            </label>
            <input
              id="password"
              type="password"
              required
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-brand-500 focus:border-transparent"
              placeholder="••••••••"
            />
          </div>

          <button
            type="submit"
            disabled={loading}
            className="w-full bg-brand-600 hover:bg-brand-700 disabled:opacity-60 text-white font-medium text-sm rounded-md py-2.5 transition-colors"
          >
            {loading ? 'Ingresando...' : 'Iniciar sesión'}
          </button>

          <div className="text-xs text-slate-400 text-center pt-2 border-t border-slate-100">
            Usuarios de prueba: <br />
            <code className="text-slate-500">admin@acity.com</code> / <code className="text-slate-500">user@acity.com</code>
            <br />
            Contraseña: <code className="text-slate-500">Password123!</code>
          </div>
        </form>
      </div>
    </div>
  );
}
