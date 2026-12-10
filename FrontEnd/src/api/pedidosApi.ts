import apiClient from './axiosClient';
import type { CreatePedidoPayload, Pedido, UpdatePedidoPayload } from '../types';

export async function getPedidos(): Promise<Pedido[]> {
  const { data } = await apiClient.get<Pedido[]>('/api/pedidos');
  return data;
}

export async function getPedidoById(id: number): Promise<Pedido> {
  const { data } = await apiClient.get<Pedido>(`/api/pedidos/${id}`);
  return data;
}

export async function createPedido(payload: CreatePedidoPayload): Promise<Pedido> {
  const { data } = await apiClient.post<Pedido>('/api/pedidos', payload);
  return data;
}

export async function updatePedido(id: number, payload: UpdatePedidoPayload): Promise<Pedido> {
  const { data } = await apiClient.put<Pedido>(`/api/pedidos/${id}`, payload);
  return data;
}

export async function deletePedido(id: number): Promise<void> {
  await apiClient.delete(`/api/pedidos/${id}`);
}
