namespace VoltLedger.Application.DTOs;
public sealed record ParametrosDimensionamento(
    double ConsumoMensalKwh,
    double IrradiacaoMediaDiaria,
    decimal TarifaEnergiaKwh,
    double FatorDesempenho = 0.80
);

