using VoltLedger.Domain.Enums;

namespace VoltLedger.Domain.Entities;

public sealed record LancamentoLedger(
    Guid Id,
    Guid PedidoId,
    string ChaveIdempotencia,
    TipoLancamentoLedger Tipo,
    decimal Valor,
    DateTime DataHoraUtc
);