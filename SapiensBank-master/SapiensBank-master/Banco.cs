using System.Text.Json;
using System.Linq;

public class Banco
{
    public List<Conta> Contas { get; set; } = new List<Conta>();

    public Banco()
    {
        GetContas();
    }

    public void GetContas()
    {
        var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var fullPath = Path.Combine(path, "SapiensBank", "banco.json");
        if (File.Exists(fullPath))
        {
            var json = File.ReadAllText(fullPath);
            var contas = JsonSerializer.Deserialize<List<Conta>>(json);
            if (contas != null)
            {
                Contas = contas;
            }
        }
    }

    public void SaveContas()
    {
        var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var directoryPath = Path.Combine(path, "SapiensBank");

        if (!Directory.Exists(directoryPath))
            Directory.CreateDirectory(directoryPath);

        var fullPath = Path.Combine(directoryPath, "banco.json");
        var json = JsonSerializer.Serialize(Contas, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(fullPath, json);
    }

    // BUSCAR CONTA
    public Conta? BuscarConta(int numero)
    {
        return Contas.FirstOrDefault(c => c.Numero == numero);
    }

    // SACAR
    public bool Sacar(int numeroConta, decimal valor)
    {
        var conta = BuscarConta(numeroConta);
        if (conta == null) return false;
        if (valor <= 0) return false;
        if (conta.SaldoDisponível < valor) return false;

        if (conta.Saldo >= valor)
        {
            conta.Saldo -= valor;
        }
        else
        {
            var restante = valor - conta.Saldo;
            conta.Saldo = 0;
            conta.Limite -= restante;
        }

        SaveContas();
        return true;
    }

    // DEPOSITAR
    public bool Depositar(int numeroConta, decimal valor)
    {
        var conta = BuscarConta(numeroConta);
        if (conta == null) return false;
        if (valor <= 0) return false;

        conta.Saldo += valor;
        SaveContas();
        return true;
    }

    // AUMENTAR LIMITE
    public bool AumentarLimite(int numeroConta, decimal valor)
    {
        var conta = BuscarConta(numeroConta);
        if (conta == null) return false;
        if (valor <= 0) return false;

        conta.Limite += valor;
        SaveContas();
        return true;
    }

    // DIMINUIR LIMITE
    public bool DiminuirLimite(int numeroConta, decimal valor)
    {
        var conta = BuscarConta(numeroConta);
        if (conta == null) return false;
        if (valor <= 0) return false;
        if (valor > conta.Limite) return false;

        conta.Limite -= valor;
        SaveContas();
        return true;
    }

    // DELETAR CONTA
    public bool DeletarConta(int numeroConta)
    {
        var conta = BuscarConta(numeroConta);
        if (conta == null) return false;

        Contas.Remove(conta);
        SaveContas();
        return true;
    }
}
