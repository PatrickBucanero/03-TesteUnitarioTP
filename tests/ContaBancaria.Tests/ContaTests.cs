using Xunit;
using ContaBancaria;

namespace ContaBancaria.Tests;

public class ContaTests
{
    // =======================================================
    //  1-5: Testes do Construtor
    // =======================================================
    [Fact]
    public void Construtor_DadosValidos_CriaContaCorretamente()
    {
        var conta = new Conta("Maria", 100);
        Assert.Equal("Maria", conta.Titular);
        Assert.Equal(100, conta.Saldo);
        Assert.True(conta.Ativa);
    }

    [Fact]
    public void Construtor_SemSaldoInicial_CriaContaComSaldoZero() =>
        Assert.Equal(0, new Conta("João").Saldo);

    [Fact]
    public void Construtor_TitularVazio_LancaArgumentException() =>
        Assert.Throws<ArgumentException>(() => new Conta(""));

    [Fact]
    public void Construtor_TitularNulo_LancaArgumentException() =>
        Assert.Throws<ArgumentException>(() => new Conta(null!));

    [Fact]
    public void Construtor_SaldoNegativo_LancaArgumentException() =>
        Assert.Throws<ArgumentException>(() => new Conta("Maria", -50));

    // =======================================================
    //  6-9: Testes para Depositar
    // =======================================================
    [Fact]
    public void Depositar_ValorValido_AtualizaSaldo()
    {
        var conta = new Conta("Maria", 100);
        conta.Depositar(50);
        Assert.Equal(150, conta.Saldo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Depositar_ValorInvalido_LancaArgumentException(decimal valor) =>
        Assert.Throws<ArgumentException>(() => new Conta("Maria").Depositar(valor));

    [Fact]
    public void Depositar_ContaInativa_LancaInvalidOperationException()
    {
        var conta = new Conta("Maria", 0);
        conta.Encerrar();
        Assert.Throws<InvalidOperationException>(() => conta.Depositar(100));
    }

    // =======================================================
    //  10-13: Testes para Sacar
    // =======================================================
    [Fact]
    public void Sacar_ValorValido_AtualizaSaldo()
    {
        var conta = new Conta("Maria", 100);
        conta.Sacar(40);
        Assert.Equal(60, conta.Saldo);
    }

    [Fact]
    public void Sacar_SaldoInsuficiente_LancaInvalidOperationException() =>
        Assert.Throws<InvalidOperationException>(() => new Conta("Maria", 50).Sacar(60));

    [Fact]
    public void Sacar_ValorNegativo_LancaArgumentException() =>
        Assert.Throws<ArgumentException>(() => new Conta("Maria", 100).Sacar(-10));

    [Fact]
    public void Sacar_ContaInativa_LancaInvalidOperationException()
    {
        var conta = new Conta("Maria", 0);
        conta.Encerrar();
        Assert.Throws<InvalidOperationException>(() => conta.Sacar(10));
    }

    // =======================================================
    //  14-16: Testes para Transferir
    // =======================================================
    [Fact]
    public void Transferir_ValorValido_AtualizaSaldoDeAmbasContas()
    {
        var origem = new Conta("Maria", 200);
        var destino = new Conta("João", 100);
        origem.Transferir(destino, 50);
        Assert.Equal(150, origem.Saldo);
        Assert.Equal(150, destino.Saldo);
    }

    [Fact]
    public void Transferir_SaldoInsuficiente_LancaInvalidOperationException() =>
        Assert.Throws<InvalidOperationException>(() => 
            new Conta("A", 10).Transferir(new Conta("B"), 50));

    [Fact]
    public void Transferir_ContaDestinoInativa_LancaInvalidOperationException()
    {
        var origem = new Conta("Maria", 100);
        var destino = new Conta("João", 0);
        destino.Encerrar();
        Assert.Throws<InvalidOperationException>(() => origem.Transferir(destino, 10));
    }

    // =======================================================
    //  17-18: Testes para Encerrar
    // =======================================================
    [Fact]
    public void Encerrar_ContaComSaldoZero_DesativaConta()
    {
        var conta = new Conta("Maria", 0);
        conta.Encerrar();
        Assert.False(conta.Ativa);
    }

    [Fact]
    public void Encerrar_ContaComSaldo_LancaInvalidOperationException() =>
        Assert.Throws<InvalidOperationException>(() => new Conta("Maria", 10).Encerrar());

    [Fact]
    public void Encerrar_ContaJaInativa_LancaInvalidOperationException()
    {
        var conta = new Conta("Maria", 0);
        conta.Encerrar();
        Assert.Throws<InvalidOperationException>(() => conta.Encerrar());
    }
}