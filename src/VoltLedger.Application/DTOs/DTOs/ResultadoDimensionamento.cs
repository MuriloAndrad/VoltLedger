namespace VoltLedger.Application.DTOs;
using VoltLedger.Domain.Entities;
public sealed record ResultadoDimensionamento(
    double PotenciaNecessariaKwp,
    double PotenciaRealInstaladaKwp,
    int QuantidadeModulos,
    IReadOnlyList<ItemPedido> ItensSugeridos,
    decimal ValorTotalKit,
    decimal EconomiaMensalEstimada
);