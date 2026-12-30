using VoltLedger.Domain.Common;
using VoltLedger.Domain.Enums;

namespace VoltLedger.Domain.Entities;

public class EstoqueCd : EntidadeBase
{
    public CentroDistribuicao CentroDistribuicao { get; private set; }
    public Guid EquipamentoId { get; private set; }
    public int QuantidadeDisponivel { get; private set; }
    public int QuantidadeReservada { get; private set; }

   
    public int QuantidadeFisicaTotal => QuantidadeDisponivel + QuantidadeReservada;

    public EstoqueCd(CentroDistribuicao centroDistribuicao, Guid equipamentoId, int quantidadeInicial)
    {
        
        if (!Enum.IsDefined(centroDistribuicao))
        {
            throw new ArgumentOutOfRangeException(nameof(centroDistribuicao), "CD inválido.");
        }

        CentroDistribuicao = centroDistribuicao;

        if (equipamentoId == Guid.Empty)
        {
            throw new ArgumentException("Equipamento inválido/não registrado", nameof(equipamentoId));
        }

        EquipamentoId = equipamentoId;
       

        if (quantidadeInicial < 0)
        {
            throw new ArgumentException("Quantidade inicial inválida", nameof(quantidadeInicial));
        }
       

        QuantidadeDisponivel = quantidadeInicial;

        QuantidadeReservada = 0;
    }

    public void AdicionarEstoque(int quantidade)
    {
        
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantidade);
        
        
        QuantidadeDisponivel += quantidade;
    }

    public void Reservar(int quantidade)
    {
        
    
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantidade);
        

        if(QuantidadeDisponivel <= quantidade)
        {
            throw new ArgumentOutOfRangeException(nameof(quantidade), "Quantidade disponível é inferior a quantidade pedida");
        }

        QuantidadeDisponivel -= quantidade;
        QuantidadeReservada += quantidade;
    }

    public void EstornarReserva(int quantidade)
    {
   

       
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantidade);
    

        if(QuantidadeReservada <= quantidade)
        {
            throw new ArgumentOutOfRangeException(nameof(quantidade), "Quantidade rservada é inferior a quantidade pedida");
        }
        QuantidadeReservada -= quantidade;
        QuantidadeDisponivel += quantidade;

    }

    public void ConfirmarSaida(int quantidade)
    {
      
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantidade);
        

        if(QuantidadeReservada <= quantidade)
        {
            throw new ArgumentOutOfRangeException(nameof(quantidade), "Quantidade rservada é inferior a quantidade pedida");
        }

        QuantidadeReservada -= quantidade;

    }
}