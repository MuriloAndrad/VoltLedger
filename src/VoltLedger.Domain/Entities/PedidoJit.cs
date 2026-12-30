using VoltLedger.Domain.Common;
using VoltLedger.Domain.Enums;

namespace VoltLedger.Domain.Entities;

public class PedidoJit : EntidadeBase
{
    private readonly List<ItemPedido> _itens = new();

    public Guid IntegradorId { get; private set; }
    public CentroDistribuicao? CentroDistribuicaoAlocado { get; private set; }
    public ModalidadePagamento ModalidadePagamento { get; private set; }
    public StatusPedido Status { get; private set; }
    public decimal ValorTotal { get; private set; }
    public DateTime DataCriacaoUtc { get; private set; }

    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

    public PedidoJit(Guid integradorId, ModalidadePagamento modalidadePagamento)
    {
        if (integradorId == Guid.Empty)
        {
            throw new ArgumentException("Integrador inválido/não registrado.", nameof(integradorId));
        }

        if (!Enum.IsDefined(modalidadePagamento))
        {
            throw new ArgumentOutOfRangeException(nameof(modalidadePagamento), "Modalidade de pagamento inválida.");
        }

        IntegradorId = integradorId;
        ModalidadePagamento = modalidadePagamento;
        Status = StatusPedido.Rascunho;
        ValorTotal = 0.0m;
        DataCriacaoUtc = DateTime.UtcNow;
    }

    public void AdicionarItem(Guid equipamentoId, int quantidade, decimal precoUnitario)
    {
        if (Status != StatusPedido.Rascunho)
        {
            throw new InvalidOperationException("Status do pedido diferente de rascunho!");
        }

        if (equipamentoId == Guid.Empty)
        {
            throw new ArgumentException("Equipamento inválido/não registrado.", nameof(equipamentoId));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantidade);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(precoUnitario);

        var existente = _itens.FirstOrDefault(i => i.EquipamentoId == equipamentoId);
        if (existente is not null)
        {
            _itens.Remove(existente);
            _itens.Add(existente with { Quantidade = existente.Quantidade + quantidade });
        }
        else
        {
            _itens.Add(new ItemPedido(equipamentoId, quantidade, precoUnitario));
        }

        RecalcularValorTotal();
    }

    public void ConfirmarReservaJit(CentroDistribuicao cd)
    {
        if (Status != StatusPedido.Rascunho)
        {
            throw new InvalidOperationException("Apenas pedidos em rascunho podem ser reservados.");
        }

        if (_itens.Count == 0)
        {
            throw new InvalidOperationException("Não é possível reservar um pedido sem itens.");
        }

        if (!Enum.IsDefined(cd))
        {
            throw new ArgumentOutOfRangeException(nameof(cd), "Centro de distribuição inválido.");
        }

        CentroDistribuicaoAlocado = cd;
        Status = StatusPedido.ReservadoJit;
    }

    public void MarcarComoPago()
    {
        if (Status != StatusPedido.ReservadoJit)
        {
            throw new InvalidOperationException("Apenas pedidos com estoque reservado podem ser marcados como pagos.");
        }

        Status = StatusPedido.Pago;
    }

    public void Cancelar()
    {
        if (Status == StatusPedido.Pago || Status == StatusPedido.Cancelado)
        {
            throw new InvalidOperationException("Pedidos pagos ou já cancelados não podem ser cancelados.");
        }

        Status = StatusPedido.Cancelado;
    }

    private void RecalcularValorTotal()
    {
        decimal subtotal = _itens.Sum(item => item.Subtotal);
        ValorTotal = ModalidadePagamento == ModalidadePagamento.AVista
            ? subtotal * 0.95m
            : subtotal;
    }
}