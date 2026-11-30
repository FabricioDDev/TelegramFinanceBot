using voiceSpend.Dominio.Entidades;

namespace voiceSpend.Dominio.Repositorios
{
    public interface ITransaccionRepository
    {
        // Escritura
        Task<Transaccion> CrearPendienteAsync(Transaccion transaccion, CancellationToken cancellationToken = default);
        Task<Transaccion?> ObtenerAsync(int idTransaccion, long idUsuarioTelegram, CancellationToken cancellationToken = default);
        Task<bool> ActualizarCategoriaAsync(int idTransaccion, long idUsuarioTelegram, int idCategoria, CancellationToken cancellationToken = default);
        Task<bool> CambiarEstadoAsync(int idTransaccion, long idUsuarioTelegram, EstadoTransaccion nuevoEstado, CancellationToken cancellationToken = default);

        // Consultas
        Task<IReadOnlyList<Transaccion>> ListarUltimosAsync(long idUsuarioTelegram, int cantidad, CancellationToken cancellationToken = default);
        Task<decimal> SumarPorMesAsync(long idUsuarioTelegram, DateOnly mes, CancellationToken cancellationToken = default);
        Task<Dictionary<string, decimal>> SumarPorCategoriaAsync(long idUsuarioTelegram, DateOnly mes, CancellationToken cancellationToken = default);
    }
}