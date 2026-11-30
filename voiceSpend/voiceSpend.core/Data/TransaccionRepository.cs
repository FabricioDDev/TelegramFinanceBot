using Microsoft.EntityFrameworkCore;
using voiceSpend.Dominio.Data;
using voiceSpend.Dominio.Entidades;

namespace voiceSpend.Dominio.Repositorios
{
    public class TransaccionRepository : ITransaccionRepository
    {
        private readonly VoiceSpendDbContext _context;

        public TransaccionRepository(VoiceSpendDbContext context)
        {
            _context = context;
        }

        public async Task<Transaccion> CrearPendienteAsync(Transaccion transaccion, CancellationToken cancellationToken = default)
        {
            transaccion.Estado = EstadoTransaccion.Pendiente;
            if (transaccion.CreadoEn == default)
                transaccion.CreadoEn = DateTime.UtcNow;

            _context.Transacciones.Add(transaccion);
            await _context.SaveChangesAsync(cancellationToken);
            return transaccion;
        }

        public async Task<Transaccion?> ObtenerAsync(int idTransaccion, long idUsuarioTelegram, CancellationToken cancellationToken = default)
        {
            return await _context.Transacciones
                .Include(t => t.Categoria)
                .FirstOrDefaultAsync(t => t.Id == idTransaccion && t.IdUsuarioTelegram == idUsuarioTelegram, cancellationToken);
        }

        public async Task<bool> ActualizarCategoriaAsync(int idTransaccion, long idUsuarioTelegram, int idCategoria, CancellationToken cancellationToken = default)
        {
            var transaccion = await _context.Transacciones
                .FirstOrDefaultAsync(t => t.Id == idTransaccion && t.IdUsuarioTelegram == idUsuarioTelegram, cancellationToken);

            if (transaccion is null)
                return false;

            transaccion.IdCategoria = idCategoria;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> CambiarEstadoAsync(int idTransaccion, long idUsuarioTelegram, EstadoTransaccion nuevoEstado, CancellationToken cancellationToken = default)
        {
            var transaccion = await _context.Transacciones
                .FirstOrDefaultAsync(t => t.Id == idTransaccion && t.IdUsuarioTelegram == idUsuarioTelegram, cancellationToken);

            if (transaccion is null)
                return false;

            transaccion.Estado = nuevoEstado;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<IReadOnlyList<Transaccion>> ListarUltimosAsync(long idUsuarioTelegram, int cantidad, CancellationToken cancellationToken = default)
        {
            return await _context.Transacciones
                .AsNoTracking()
                .Include(t => t.Categoria)
                .Where(t => t.IdUsuarioTelegram == idUsuarioTelegram && t.Estado == EstadoTransaccion.Confirmado)
                .OrderByDescending(t => t.Fecha)
                .ThenByDescending(t => t.Id)
                .Take(cantidad)
                .ToListAsync(cancellationToken);
        }

        public async Task<decimal> SumarPorMesAsync(long idUsuarioTelegram, DateOnly mes, CancellationToken cancellationToken = default)
        {
            var inicioMes = new DateOnly(mes.Year, mes.Month, 1);
            var finMes = inicioMes.AddMonths(1);

            return await _context.Transacciones
                .AsNoTracking()
                .Where(t => t.IdUsuarioTelegram == idUsuarioTelegram
                         && t.Estado == EstadoTransaccion.Confirmado
                         && t.Fecha >= inicioMes
                         && t.Fecha < finMes)
                .SumAsync(t => (decimal?)t.Monto, cancellationToken) ?? 0m;
        }

        public async Task<Dictionary<string, decimal>> SumarPorCategoriaAsync(long idUsuarioTelegram, DateOnly mes, CancellationToken cancellationToken = default)
        {
            var inicioMes = new DateOnly(mes.Year, mes.Month, 1);
            var finMes = inicioMes.AddMonths(1);

            return await _context.Transacciones
                .AsNoTracking()
                .Where(t => t.IdUsuarioTelegram == idUsuarioTelegram
                         && t.Estado == EstadoTransaccion.Confirmado
                         && t.Fecha >= inicioMes
                         && t.Fecha < finMes)
                .GroupBy(t => t.Categoria.Nombre)
                .Select(g => new { Categoria = g.Key, Total = g.Sum(t => t.Monto) })
                .ToDictionaryAsync(x => x.Categoria, x => x.Total, cancellationToken);
        }
    }
}