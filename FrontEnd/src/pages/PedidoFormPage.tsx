import { useEffect, useState, type FormEvent } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import * as pedidosApi from '../api/pedidosApi';
import { getApiErrorMessage } from '../api/axiosClient';
import { ESTADOS_PEDIDO } from '../types';

function todayISODate(): string {
  return new Date().toISOString().slice(0, 10);
}

interface FormState {
  numeroPedido: string;
  cliente: string;
  fecha: string;
  total: string;
  estado: string;
}

const emptyForm: FormState = {
  numeroPedido: '',
  cliente: '',
  fecha: todayISODate(),
  total: '',
  estado: 'Registrado',
};

export default function PedidoFormPage() {
  const { id } = useParams<{ id: string }>();
  const isEditMode = Boolean(id);
  const navigate = useNavigate();

  const [form, setForm] = useState<FormState>(emptyForm);
  const [loading, setLoading] = useState(isEditMode);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!isEditMode || !id) return;

    (async () => {
      try {
        const pedido = await pedidosApi.getPedidoById(Number(id));
        setForm({
          numeroPedido: pedido.numeroPedido,
          cliente: pedido.cliente,
          fecha: pedido.fecha.slice(0, 10),
          total: String(pedido.total),
          estado: pedido.estado,
        });
      } catch (err) {
        setError(getApiErrorMessage(err, 'No se pudo cargar el pedido.'));
      } finally {
        setLoading(false);
      }
    })();
  }, [id, isEditMode]);

  function updateField<K extends keyof FormState>(field: K, value: FormState[K]) {
    setForm((prev) => ({ ...prev, [field]: value }));
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);

    const totalNumerico = parseFloat(form.total);
    if (Number.isNaN(totalNumerico) || totalNumerico <= 0) {
      setError('El total debe ser un número mayor a 0.');
      return;
    }

    setSaving(true);
    try {
      if (isEditMode && id) {
        await pedidosApi.updatePedido(Number(id), {
          cliente: form.cliente,
          fecha: form.fecha,
          total: totalNumerico,
          estado: form.estado,
        });
      } else {
        await pedidosApi.createPedido({
          numeroPedido: form.numeroPedido,
          cliente: form.cliente,
          fecha: form.fecha,
          total: totalNumerico,
          estado: form.estado,
        });
      }
      navigate('/pedidos');
    } catch (err) {
      setError(getApiErrorMessage(err, 'No se pudo guardar el pedido.'));
    } finally {
      setSaving(false);
    }
  }

  if (loading) {
    return <div className="text-center text-slate-400 text-sm py-10">Cargando pedido...</div>;
  }

  return (
    <div className="max-w-xl">
      <h1 className="text-2xl font-bold text-slate-800 mb-1">
        {isEditMode ? 'Editar Pedido' : 'Nuevo Pedido'}
      </h1>
      <p className="text-sm text-slate-500 mb-6">
        {isEditMode
          ? 'Modifica los datos del pedido y guarda los cambios.'
          : 'Completa los datos para registrar un nuevo pedido.'}
      </p>

      <form onSubmit={handleSubmit} className="bg-white rounded-xl border border-slate-200 p-6 space-y-4">
        {error && (
          <div className="bg-red-50 text-red-700 text-sm rounded-md px-3 py-2 border border-red-100">
            {error}
          </div>
        )}

        <div>
          <label className="block text-sm font-medium text-slate-700 mb-1">Número de Pedido</label>
          <input
            type="text"
            required
            disabled={isEditMode}
            value={form.numeroPedido}
            onChange={(e) => updateField('numeroPedido', e.target.value)}
            placeholder="PED-004"
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm disabled:bg-slate-100 disabled:text-slate-500 focus:outline-none focus:ring-2 focus:ring-brand-500"
          />
          {isEditMode && (
            <p className="text-xs text-slate-400 mt-1">El número de pedido no se puede modificar.</p>
          )}
        </div>

        <div>
          <label className="block text-sm font-medium text-slate-700 mb-1">Cliente</label>
          <input
            type="text"
            required
            value={form.cliente}
            onChange={(e) => updateField('cliente', e.target.value)}
            placeholder="Nombre del cliente"
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-brand-500"
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-sm font-medium text-slate-700 mb-1">Fecha</label>
            <input
              type="date"
              required
              value={form.fecha}
              onChange={(e) => updateField('fecha', e.target.value)}
              className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-brand-500"
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-slate-700 mb-1">Total</label>
            <input
              type="number"
              step="0.01"
              min="0.01"
              required
              value={form.total}
              onChange={(e) => updateField('total', e.target.value)}
              placeholder="0.00"
              className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-brand-500"
            />
          </div>
        </div>

        <div>
          <label className="block text-sm font-medium text-slate-700 mb-1">Estado</label>
          <select
            value={form.estado}
            onChange={(e) => updateField('estado', e.target.value)}
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-brand-500"
          >
            {ESTADOS_PEDIDO.map((estado) => (
              <option key={estado} value={estado}>
                {estado}
              </option>
            ))}
          </select>
        </div>

        <div className="flex justify-end gap-3 pt-2">
          <button
            type="button"
            onClick={() => navigate('/pedidos')}
            className="text-sm font-medium text-slate-600 hover:text-slate-800 px-4 py-2.5"
          >
            Cancelar
          </button>
          <button
            type="submit"
            disabled={saving}
            className="bg-brand-600 hover:bg-brand-700 disabled:opacity-60 text-white text-sm font-medium rounded-md px-5 py-2.5 transition-colors"
          >
            {saving ? 'Guardando...' : isEditMode ? 'Guardar cambios' : 'Crear Pedido'}
          </button>
        </div>
      </form>
    </div>
  );
}
