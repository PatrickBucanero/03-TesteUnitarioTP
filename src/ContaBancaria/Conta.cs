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
        if (!Ativa) throw new InvalidOperationException();
        if (valor <= 0) throw new ArgumentException();

        Saldo += valor;
    }

    public void Sacar(decimal valor)
    {
        if (!Ativa) throw new InvalidOperationException();
        if (valor <= 0) throw new ArgumentException();
        if (valor > Saldo) throw new InvalidOperationException();

        Saldo -= valor;
    }

    public void Transferir(Conta destino, decimal valor)
    {
        if (!Ativa || !destino.Ativa) throw new InvalidOperationException();
        if (valor <= 0) throw new ArgumentException();
        if (valor > Saldo) throw new InvalidOperationException();

        this.Sacar(valor);
        destino.Depositar(valor);
    }

    public void Encerrar()
    {
        if (!Ativa) throw new InvalidOperationException();
        if (Saldo > 0) throw new InvalidOperationException();

        Ativa = false;
    }
}