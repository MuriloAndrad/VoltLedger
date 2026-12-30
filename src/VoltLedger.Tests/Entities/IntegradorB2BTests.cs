
using VoltLedger.Domain.Entities;

namespace VoltLedger.Tests.Entities;

public class IntegradorB2BTests
{
    // ==========================================
    // CONSTRUÇÃO
    // ==========================================

    [Fact]
    public void DeveCriarIntegradorComEstadoInicialCorreto()
    {
        IntegradorB2B integrador = new IntegradorB2B(
            "123", "456", "EnergiaVita", "Nordeste", 10000m
        );

        Assert.Equal(0m, integrador.LimiteCreditoUtilizado);
        Assert.False(integrador.Ativo);
    }

    [Fact]
    public void DeveImpedirCriacaoComLimiteNegativo()
    {
        Assert.Throws<LimiteCreditoNegException>(
            () => new IntegradorB2B("123", "456", "EnergiaVita", "Nordeste", -10000m)
        );
    }

    // ==========================================
    // ATIVAÇÃO
    // ==========================================

    [Fact]
    public void DeveAtivarIntegradorComDadosValidos()
    {
        IntegradorB2B integrador = CriarIntegrador();

        integrador.AtivarIntegrador();

        Assert.True(integrador.Ativo);
    }

    [Fact]
    public void DeveImpedirAtivacaoSemCnpj()
    {
        IntegradorB2B integrador = new(
            "", "456", "EnergiaVita", "Nordeste", 10000m
        );

        Assert.Throws<InvalidOperationException>(
            () => integrador.AtivarIntegrador()
        );

        Assert.False(integrador.Ativo);
    }

    [Fact]
    public void DeveImpedirAtivacaoSemCnae()
    {
        IntegradorB2B integrador = new(
            "123", "", "EnergiaVita", "Nordeste", 10000m
        );

        Assert.Throws<InvalidOperationException>(
            () => integrador.AtivarIntegrador()
        );

        Assert.False(integrador.Ativo);
    }

    [Fact]
    public void DeveImpedirAtivacaoSemCnpjECnae()
    {
        IntegradorB2B integrador = new(
            "", "", "EnergiaVita", "Nordeste", 10000m
        );

        Assert.Throws<InvalidOperationException>(
            () => integrador.AtivarIntegrador()
        );

        Assert.False(integrador.Ativo);
    }

    // ==========================================
    // RESERVA DE CRÉDITO
    // ==========================================

    [Fact]
    public void DeveReservarCreditoComSucesso()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        integrador.ReservarCredito(3000m);

        Assert.Equal(3000m, integrador.LimiteCreditoUtilizado);
    }

    [Fact]
    public void DeveReservarExatamenteOLimiteDisponivel()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        integrador.ReservarCredito(10000m);

        Assert.Equal(10000m, integrador.LimiteCreditoUtilizado);
    }

    [Fact]
    public void DeveImpedirReservaComIntegradorInativo()
    {
        IntegradorB2B integrador = CriarIntegrador();

        Assert.Throws<InvalidOperationException>(
            () => integrador.ReservarCredito(1000m)
        );

        Assert.Equal(0m, integrador.LimiteCreditoUtilizado);
    }

    [Fact]
    public void DeveImpedirReservaComValorZero()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        Assert.Throws<InvalidOperationException>(
            () => integrador.ReservarCredito(0m)
        );
    }

    [Fact]
    public void DeveImpedirReservaComValorNegativo()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        Assert.Throws<InvalidOperationException>(
            () => integrador.ReservarCredito(-100m)
        );
    }

    [Fact]
    public void DeveImpedirReservaAcimaDoLimiteDisponivel()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        Assert.Throws<InvalidOperationException>(
            () => integrador.ReservarCredito(10001m)
        );

        Assert.Equal(0m, integrador.LimiteCreditoUtilizado);
    }

    [Fact]
    public void DeveConsiderarCreditoJaUtilizadoAoRealizarNovaReserva()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        integrador.ReservarCredito(7000m);

        Assert.Throws<InvalidOperationException>(
            () => integrador.ReservarCredito(4000m)
        );

        Assert.Equal(7000m, integrador.LimiteCreditoUtilizado);
    }

    // ==========================================
    // LIBERAÇÃO DE CRÉDITO
    // ==========================================

    [Fact]
    public void DeveLiberarCreditoComSucesso()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        integrador.ReservarCredito(5000m);
        integrador.LiberarCredito(2000m);

        Assert.Equal(3000m, integrador.LimiteCreditoUtilizado);
    }

    [Fact]
    public void DeveLiberarTodoCreditoUtilizado()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        integrador.ReservarCredito(5000m);
        integrador.LiberarCredito(5000m);

        Assert.Equal(0m, integrador.LimiteCreditoUtilizado);
    }

    [Fact]
    public void DeveImpedirLiberacaoComValorZero()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        integrador.ReservarCredito(3000m);

        Assert.Throws<InvalidOperationException>(
            () => integrador.LiberarCredito(0m)
        );
    }

    [Fact]
    public void DeveImpedirLiberacaoComValorNegativo()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        integrador.ReservarCredito(3000m);

        Assert.Throws<InvalidOperationException>(
            () => integrador.LiberarCredito(-100m)
        );
    }

    [Fact]
    public void DeveImpedirLiberacaoAcimaDoCreditoUtilizado()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        integrador.ReservarCredito(3000m);

        Assert.Throws<InvalidOperationException>(
            () => integrador.LiberarCredito(4000m)
        );

        Assert.Equal(3000m, integrador.LimiteCreditoUtilizado);
    }

    [Fact]
    public void DeveImpedirLiberacaoQuandoNaoExisteCreditoUtilizado()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        Assert.Throws<InvalidOperationException>(
            () => integrador.LiberarCredito(100m)
        );
    }

    [Fact]
    public void DevePermitirLiberarCreditoComIntegradorInativo()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        integrador.ReservarCredito(3000m);

        // O integrador foi desativado para representar o cenário.
        // O método de desativação ainda precisará ser implementado.
        // Por enquanto, este teste depende de uma forma de desativá-lo.
    }

    // ==========================================
    // INTEGRIDADE DO CRÉDITO
    // ==========================================

    [Fact]
    public void DeveRestaurarCreditoAposReservaELiberacao()
    {
        IntegradorB2B integrador = CriarIntegradorAtivo();

        integrador.ReservarCredito(6000m);
        integrador.LiberarCredito(6000m);

        Assert.Equal(0m, integrador.LimiteCreditoUtilizado);
        Assert.Equal(10000m, integrador.LimiteCreditoTotal);
    }

    // ==========================================
    // MÉTODOS AUXILIARES
    // ==========================================

    private static IntegradorB2B CriarIntegrador()
    {
        return new IntegradorB2B(
            "123", "456", "EnergiaVita", "Nordeste", 10000m
        );
    }

    //METODO DE AUXILIO
    private static IntegradorB2B CriarIntegradorAtivo()
    {
        IntegradorB2B integrador = CriarIntegrador();

        integrador.AtivarIntegrador();

        return integrador;
    }
}
