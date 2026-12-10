import { Link } from 'react-router-dom';

export default function NotFoundPage() {
  return (
    <div className="min-h-screen flex flex-col items-center justify-center text-center px-4">
      <div className="text-5xl mb-4">🧭</div>
      <h1 className="text-2xl font-bold text-slate-800">Página no encontrada</h1>
      <p className="text-slate-500 mt-2 mb-6">La ruta que buscas no existe.</p>
      <Link to="/pedidos" className="text-brand-600 hover:underline font-medium">
        Volver a Pedidos
      </Link>
    </div>
  );
}
