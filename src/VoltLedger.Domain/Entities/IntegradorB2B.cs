using VoltLedger.Domain.Common;

namespace VoltLedger.Domain.Entities;

public class LimiteCreditoNegException : Exception
{
    public LimiteCreditoNegException() : base("O limite está negativo"){
        
    }
}
        
public class IntegradorB2B : EntidadeBase
{
    public string Cnpj {get; private set;}
    public string Cnae {get; private set;}
    public string RazaoSocial {get; private set;}
    public string RegiaoDestino {get; private set;}
    public decimal LimiteCreditoTotal {get; private set;}

    public decimal LimiteCreditoUtilizado {get; private set;}
    public bool Ativo {get; private set;}

    public IntegradorB2B(string Cnpj, string Cnae, string RazaoSocial, string RegiaoDestino, decimal LimiteCreditoTotal)
    {       
        this.Cnpj = Cnpj;
        this.Cnae = Cnae;
        this.RazaoSocial = RazaoSocial;
        this.RegiaoDestino = RegiaoDestino;
        if (LimiteCreditoTotal < 0)
        {
            throw new LimiteCreditoNegException();
        }
        this.LimiteCreditoTotal = LimiteCreditoTotal;
        this.LimiteCreditoUtilizado = 0m;
        this.Ativo = false;
    }

    public void ReservarCredito(decimal valor)
    {
        if (!Ativo)
        {
            throw new InvalidOperationException();

        }

        if(valor <= 0)
        {
            throw new InvalidOperationException();

        }

        decimal limiteAtual = LimiteCreditoTotal - LimiteCreditoUtilizado;

        if (limiteAtual < valor)
        {
            throw new InvalidOperationException();
        }

        LimiteCreditoUtilizado += valor;

    }

    public void AtivarIntegrador()
    {
        if (string.IsNullOrWhiteSpace(Cnpj) || string.IsNullOrWhiteSpace(Cnae))
        {
            throw new InvalidOperationException();
        }

        Ativo = true;
    }

    public void LiberarCredito(decimal valor)
    {
      
        if(valor <= 0)
        {
            throw new InvalidOperationException();

        }

        if (valor > LimiteCreditoUtilizado)
        {
            throw new InvalidOperationException();

        }

        LimiteCreditoUtilizado -= valor;
        

    }

}