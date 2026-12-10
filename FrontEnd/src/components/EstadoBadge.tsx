const estadoStyles: Record<string, string> = {
  Registrado: 'bg-slate-100 text-slate-700',
  'En Proceso': 'bg-amber-100 text-amber-700',
  Completado: 'bg-green-100 text-green-700',
  Cancelado: 'bg-red-100 text-red-700',
};

export default function EstadoBadge({ estado }: { estado: string }) {
  const style = estadoStyles[estado] ?? 'bg-slate-100 text-slate-700';
  return (
    <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${style}`}>
      {estado}
    </span>
  );
}
