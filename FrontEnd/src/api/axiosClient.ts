import axios, { type AxiosError } from 'axios';
import type { ApiErrorResponse } from '../types';

export const API_BASE_URL = import.meta.env.VITE_API_URL || 'https://localhost:7064';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Adjunta el token JWT a cada request saliente (si existe en sesión)
apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token && config.headers) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Si el backend responde 401 (token inválido/expirado), limpia la sesión y redirige a login
apiClient.interceptors.response.use(
  (response) => response,
  (error: AxiosError<ApiErrorResponse>) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('usuario');
      if (window.location.pathname !== '/login') {
        window.location.href = '/login';
      }
    }
    return Promise.reject(error);
  }
);

/** Extrae un mensaje de error legible desde una respuesta de la API (o un fallback genérico). */
export function getApiErrorMessage(error: unknown, fallback = 'Ocurrió un error inesperado.'): string {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as ApiErrorResponse | undefined;
    if (data?.message) return data.message;
    if (error.code === 'ERR_NETWORK') return 'No se pudo conectar con el servidor. Verifica que la API esté corriendo.';
  }
  return fallback;
}

export default apiClient;
