import { createContext, useContext, useState, type ReactNode } from 'react';
import * as authApi from '../api/authApi';
import { getApiErrorMessage } from '../api/axiosClient';
import type { LoginPayload } from '../types';

interface AuthUser {
  email: string;
  nombre: string;
  rol: string;
}

interface AuthContextValue {
  user: AuthUser | null;
  isAuthenticated: boolean;
  loading: boolean;
  error: string | null;
  login: (payload: LoginPayload) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

function readStoredUser(): AuthUser | null {
  const raw = localStorage.getItem('usuario');
  if (!raw) return null;
  try {
    return JSON.parse(raw) as AuthUser;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(() => readStoredUser());
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleLogin(payload: LoginPayload) {
    setLoading(true);
    setError(null);
    try {
      const response = await authApi.login(payload);
      const authUser: AuthUser = { email: response.email, nombre: response.nombre, rol: response.rol };

      localStorage.setItem('token', response.token);
      localStorage.setItem('usuario', JSON.stringify(authUser));
      setUser(authUser);
    } catch (err) {
      const message = getApiErrorMessage(err, 'No se pudo iniciar sesión.');
      setError(message);
      throw new Error(message);
    } finally {
      setLoading(false);
    }
  }

  function handleLogout() {
    localStorage.removeItem('token');
    localStorage.removeItem('usuario');
    setUser(null);
  }

  const value: AuthContextValue = {
    user,
    isAuthenticated: !!user && !!localStorage.getItem('token'),
    loading,
    error,
    login: handleLogin,
    logout: handleLogout,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth debe usarse dentro de un <AuthProvider>');
  return ctx;
}
