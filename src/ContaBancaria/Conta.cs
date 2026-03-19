namespace ContaBancaria;

public class Conta
{
    public string Titular { get; private set; }
    public decimal Saldo { get; private set; }
    public bool Ativa { get; private set; }

    public Conta(string titular, decimal saldoInicial = 0)
    {
        if (string.IsNullOrWhiteSpace(titular)) throw new ArgumentException(nameof(titular));
        if (saldoInicial < 0) throw new ArgumentException(nameof(saldoInicial));

        Titular = titular;
        Saldo = saldoInicial;
        Ativa = true;
    }

    public void Depositar(decimal valor)
    {
        ValidarContaAtiva();
        ValidarValorPositivo(valor);

        Saldo += valor;
    }

    public void Sacar(decimal valor)
    {
        ValidarContaAtiva();
        ValidarValorPositivo(valor);
        if (valor > Saldo) throw new InvalidOperationException("Saldo insuficiente.");

        Saldo -= valor;
    }

    public void Transferir(Conta destino, decimal valor)
    {
        // A regra diz: ambas devem estar ativas
        this.ValidarContaAtiva();
        destino.ValidarContaAtiva();
        
        // O Sacar já valida valor positivo e saldo
        this.Sacar(valor);
        destino.Depositar(valor);
    }

    public void Encerrar()
    {
        ValidarContaAtiva();
        if (Saldo > 0) throw new InvalidOperationException("Conta com saldo.");

        Ativa = false;
    }

    // Métodos privados para evitar repetição de código (DRY - Don't Repeat Yourself)
    private void ValidarContaAtiva()
    {
        if (!Ativa) throw new InvalidOperationException("Operação não permitida: conta inativa.");
    }

    private void ValidarValorPositivo(decimal valor)
    {
        if (valor <= 0) throw new ArgumentException("O valor deve ser maior que zero.");
    }
}