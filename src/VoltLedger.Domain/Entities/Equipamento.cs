using VoltLedger.Domain.Common;
using VoltLedger.Domain.Enums;

namespace VoltLedger.Domain.Entities;

public class Equipamento : EntidadeBase
{
    public string SKU {get; private set;}
    public string Nome {get; private set;}
    public string Descricao {get; private set;}
    public CategoriaEquipamento Categoria {get; private set;}
    public decimal PrecoUnitario {get; private set;}

    public double PotenciaNominal {get; private set;}
    public bool Ativo {get; private set;}

    public Equipamento(string SKU, string Nome, string Descricao, CategoriaEquipamento Categoria, decimal PrecoUnitario, double PotenciaNominal)
    {
        if (string.IsNullOrWhiteSpace(SKU))
        {
            throw new ArgumentException("O SKU é obrigatótrio: ", nameof(SKU));
        }
        this.SKU = SKU;
        if (string.IsNullOrWhiteSpace(Nome))
        {
            throw new ArgumentException("O nome é obrigatório: ", nameof(Nome));
        }
        this.Nome = Nome;
        this.Descricao = Descricao;
        if (!Enum.IsDefined(Categoria))
        {
            throw new ArgumentOutOfRangeException(nameof(Categoria), "Categoria de equipamento inválida.");
        }
        this.Categoria = Categoria;
        if (PrecoUnitario <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PrecoUnitario), "O preço deve ser maior que zero");
        }
        this.PrecoUnitario = PrecoUnitario;

        if (PotenciaNominal <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PotenciaNominal), "A potencia nominal deve ser maior que zero");
        }
        this.PotenciaNominal = PotenciaNominal;

        Ativo = true;


    }

    public void DesativarEquipamento()
    {
        Ativo = false;
    }


}