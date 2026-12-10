import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import PrivateRoute from './components/PrivateRoute';
import AppLayout from './components/AppLayout';
import LoginPage from './pages/LoginPage';
import PedidosListPage from './pages/PedidosListPage';
import PedidoFormPage from './pages/PedidoFormPage';
import NotFoundPage from './pages/NotFoundPage';

export default function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <Routes>
          <Route path="/login" element={<LoginPage />} />

          <Route element={<PrivateRoute />}>
            <Route element={<AppLayout />}>
              <Route path="/pedidos" element={<PedidosListPage />} />
              <Route path="/pedidos/nuevo" element={<PedidoFormPage />} />
              <Route path="/pedidos/:id/editar" element={<PedidoFormPage />} />
            </Route>
          </Route>

          <Route path="/" element={<Navigate to="/pedidos" replace />} />
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}
