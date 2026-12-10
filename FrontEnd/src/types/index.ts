export interface Pedido {
  id: number;
  numeroPedido: string;
  cliente: string;
  fecha: string;
  total: number;
  estado: string;
}

export type EstadoPedido = 'Registrado' | 'En Proceso' | 'Completado' | 'Cancelado';

export const ESTADOS_PEDIDO: EstadoPedido[] = ['Registrado', 'En Proceso', 'Completado', 'Cancelado'];

export interface CreatePedidoPayload {
  numeroPedido: string;
  cliente: string;
  fecha: string;
  total: number;
  estado?: string;
}

export interface UpdatePedidoPayload {
  cliente: string;
  fecha: string;
  total: number;
  estado: string;
}

export interface LoginPayload {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiresIn: number;
  email: string;
  nombre: string;
  rol: string;
}

export interface ApiErrorResponse {
  status: number;
  message: string;
  traceId?: string;
}
