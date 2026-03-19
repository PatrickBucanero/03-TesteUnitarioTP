using Xunit;
using ContaBancaria;

namespace ContaBancaria.Tests;

/// <summary>
/// Testes unitários para a classe Conta.
/// 
/// PARTE 1 — Testes de exemplo (Construtor) já estão prontos.
///           Observe o padrão AAA e o uso de [Fact] e [Theory].
///
/// PARTE 2 — Você deve escrever os testes para os demais métodos
///           seguindo rigorosamente o ciclo TDD: Red → Green → Refactor.
///
/// Para cada método da classe Conta, crie testes que cubram:
///   ✅ O cenário de sucesso (caminho feliz)
///   ❌ Cada regra de validação (cenários de exceção)
///   🔄 Casos de borda (valores limites)
/// </summary>
public class ContaTests
{
   // =======================================================
    //  Testes para Depositar (4 testes)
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
    public void Depositar_ValorInvalido_LancaArgumentException(decimal valor)
    {
        var conta = new Conta("Maria", 100);
        Assert.Throws<ArgumentException>(() => conta.Depositar(valor));
    }

    [Fact]
    public void Depositar_ContaInativa_LancaInvalidOperationException()
    {
        var conta = new Conta("Maria", 0);
        conta.Encerrar(); 
        Assert.Throws<InvalidOperationException>(() => conta.Depositar(100));
    }

    // =======================================================
    //  Testes para Sacar (4 testes)
    // =======================================================
    [Fact]
    public void Sacar_ValorValido_AtualizaSaldo()
    {
        var conta = new Conta("Maria", 100);
        conta.Sacar(40);
        Assert.Equal(60, conta.Saldo);
    }

    [Fact]
    public void Sacar_SaldoInsuficiente_LancaInvalidOperationException()
    {
        var conta = new Conta("Maria", 50);
        Assert.Throws<InvalidOperationException>(() => conta.Sacar(60));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Sacar_ValorInvalido_LancaArgumentException(decimal valor)
    {
        var conta = new Conta("Maria", 100);
        Assert.Throws<ArgumentException>(() => conta.Sacar(valor));
    }

    [Fact]
    public void Sacar_ContaInativa_LancaInvalidOperationException()
    {
        var conta = new Conta("Maria", 100);
        conta.Encerrar(); // Para falhar aqui, Encerrar precisa estar ok, mas o Sacar vai dar NotImplemented
        Assert.Throws<InvalidOperationException>(() => conta.Sacar(10));
    }

    // =======================================================
    //  Testes para Transferir (5 testes)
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
    public void Transferir_SaldoInsuficiente_LancaInvalidOperationException()
    {
        var origem = new Conta("Maria", 30);
        var destino = new Conta("João", 100);
        Assert.Throws<InvalidOperationException>(() => origem.Transferir(destino, 50));
    }

    [Fact]
    public void Transferir_ValorInvalido_LancaArgumentException()
    {
        var origem = new Conta("Maria", 100);
        var destino = new Conta("João", 100);
        Assert.Throws<ArgumentException>(() => origem.Transferir(destino, -10));
    }

    [Fact]
    public void Transferir_ContaOrigemInativa_LancaInvalidOperationException()
    {
        var origem = new Conta("Maria", 0);
        var destino = new Conta("João", 100);
        origem.Encerrar();
        Assert.Throws<InvalidOperationException>(() => origem.Transferir(destino, 10));
    }

    [Fact]
    public void Transferir_ContaDestinoInativa_LancaInvalidOperationException()
    {
        var origem = new Conta("Maria", 100);
        var destino = new Conta("João", 0);
        destino.Encerrar();
        Assert.Throws<InvalidOperationException>(() => origem.Transferir(destino, 10));
    }

    // =======================================================
    //  Testes para Encerrar (3 testes)
    // =======================================================
    [Fact]
    public void Encerrar_ContaComSaldoZero_DesativaConta()
    {
        var conta = new Conta("Maria", 0);
        conta.Encerrar();
        Assert.False(conta.Ativa);
    }

    [Fact]
    public void Encerrar_ContaComSaldo_LancaInvalidOperationException()
    {
        var conta = new Conta("Maria", 10);
        Assert.Throws<InvalidOperationException>(() => conta.Encerrar());
    }

    [Fact]
    public void Encerrar_ContaJaInativa_LancaInvalidOperationException()
    {
        var conta = new Conta("Maria", 0);
        conta.Encerrar();
        Assert.Throws<InvalidOperationException>(() => conta.Encerrar());
    }

}
