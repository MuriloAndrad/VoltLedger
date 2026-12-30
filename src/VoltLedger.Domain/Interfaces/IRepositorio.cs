namespace VoltLedger.Domain.Interfaces;
using VoltLedger.Domain.Common;

public interface IRepositorio<T> where T : EntidadeBase
{
    Task<T?> ObterPorIdAsync(Guid id);
    Task<IReadOnlyList<T>> ListarTodosAsync();
    Task AdicionarAsync(T entidade);
    Task AtualizarAsync(T entidade);

}