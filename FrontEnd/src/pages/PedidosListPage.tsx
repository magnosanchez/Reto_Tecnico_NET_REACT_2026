import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import * as pedidosApi from '../api/pedidosApi';
import { getApiErrorMessage } from '../api/axiosClient';
import type { Pedido } from '../types';
import EstadoBadge from '../components/EstadoBadge';

export default function PedidosListPage() {
  const [pedidos, setPedidos] = useState<Pedido[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [pedidoAEliminar, setPedidoAEliminar] = useState<Pedido | null>(null);
  const [deleting, setDeleting] = useState(false);

  async function cargarPedidos() {
    setLoading(true);
    setError(null);
    try {
      const data = await pedidosApi.getPedidos();
      setPedidos(data);
    } catch (err) {
      setError(getApiErrorMessage(err, 'No se pudieron cargar los pedidos.'));
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    cargarPedidos();
  }, []);

  async function confirmarEliminacion() {
    if (!pedidoAEliminar) return;
    setDeleting(true);
    try {
      await pedidosApi.deletePedido(pedidoAEliminar.id);
      setPedidos((prev) => prev.filter((p) => p.id !== pedidoAEliminar.id));
      setPedidoAEliminar(null);
    } catch (err) {
      setError(getApiErrorMessage(err, 'No se pudo eliminar el pedido.'));
    } finally {
      setDeleting(false);
    }
  }

  const totalPedidos = pedidos.length;
  const totalMonto = pedidos.reduce((acc, p) => acc + p.total, 0);

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-2xl font-bold text-slate-800">Pedidos</h1>
          <p className="text-sm text-slate-500 mt-1">
            {totalPedidos} pedido{totalPedidos !== 1 && 's'} · Total acumulado:{' '}
            <span className="font-semibold text-slate-700">
              {totalMonto.toLocaleString('es-PE', { style: 'currency', currency: 'USD' })}
            </span>
          </p>
        </div>
        <Link
          to="/pedidos/nuevo"
          className="bg-brand-600 hover:bg-brand-700 text-white text-sm font-medium rounded-md px-4 py-2.5 transition-colors"
        >
          + Nuevo Pedido
        </Link>
      </div>

      {error && (
        <div className="bg-red-50 text-red-700 text-sm rounded-md px-4 py-3 border border-red-100 mb-4">
          {error}
        </div>
      )}

      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        {loading ? (
          <div className="p-10 text-center text-slate-400 text-sm">Cargando pedidos...</div>
        ) : pedidos.length === 0 ? (
          <div className="p-10 text-center text-slate-400 text-sm">
            No hay pedidos registrados todavía.{' '}
            <Link to="/pedidos/nuevo" className="text-brand-600 hover:underline">
              Crea el primero
            </Link>
            .
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="min-w-full divide-y divide-slate-200 text-sm">
              <thead className="bg-slate-50">
                <tr>
                  <th className="px-4 py-3 text-left font-medium text-slate-500">N° Pedido</th>
                  <th className="px-4 py-3 text-left font-medium text-slate-500">Cliente</th>
                  <th className="px-4 py-3 text-left font-medium text-slate-500">Fecha</th>
                  <th className="px-4 py-3 text-right font-medium text-slate-500">Total</th>
                  <th className="px-4 py-3 text-left font-medium text-slate-500">Estado</th>
                  <th className="px-4 py-3 text-right font-medium text-slate-500">Acciones</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {pedidos.map((pedido) => (
                  <tr key={pedido.id} className="hover:bg-slate-50">
                    <td className="px-4 py-3 font-medium text-slate-700">{pedido.numeroPedido}</td>
                    <td className="px-4 py-3 text-slate-600">{pedido.cliente}</td>
                    <td className="px-4 py-3 text-slate-500">
                      {new Date(pedido.fecha).toLocaleDateString('es-PE')}
                    </td>
                    <td className="px-4 py-3 text-right text-slate-700">
                      {pedido.total.toLocaleString('es-PE', { style: 'currency', currency: 'USD' })}
                    </td>
                    <td className="px-4 py-3">
                      <EstadoBadge estado={pedido.estado} />
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex justify-end gap-3">
                        <Link
                          to={`/pedidos/${pedido.id}/editar`}
                          className="text-brand-600 hover:text-brand-700 font-medium"
                        >
                          Editar
                        </Link>
                        <button
                          onClick={() => setPedidoAEliminar(pedido)}
                          className="text-red-500 hover:text-red-700 font-medium"
                        >
                          Eliminar
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {pedidoAEliminar && (
        <div className="fixed inset-0 bg-slate-900/40 flex items-center justify-center px-4 z-20">
          <div className="bg-white rounded-xl p-6 max-w-sm w-full shadow-lg">
            <h2 className="text-lg font-semibold text-slate-800">¿Eliminar pedido?</h2>
            <p className="text-sm text-slate-500 mt-2">
              Se eliminará el pedido <strong>{pedidoAEliminar.numeroPedido}</strong> de{' '}
              {pedidoAEliminar.cliente}. Esta acción no se puede deshacer desde la interfaz.
            </p>
            <div className="flex justify-end gap-3 mt-6">
              <button
                onClick={() => setPedidoAEliminar(null)}
                disabled={deleting}
                className="text-sm font-medium text-slate-600 hover:text-slate-800 px-4 py-2"
              >
                Cancelar
              </button>
              <button
                onClick={confirmarEliminacion}
                disabled={deleting}
                className="text-sm font-medium text-white bg-red-600 hover:bg-red-700 disabled:opacity-60 rounded-md px-4 py-2"
              >
                {deleting ? 'Eliminando...' : 'Sí, eliminar'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
