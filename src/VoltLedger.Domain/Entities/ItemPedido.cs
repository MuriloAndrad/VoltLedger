namespace VoltLedger.Domain.Entities;

public sealed record ItemPedido(Guid EquipamentoId, int Quantidade, decimal PrecoUnitario)
{
    public decimal Subtotal => Quantidade * PrecoUnitario;
}