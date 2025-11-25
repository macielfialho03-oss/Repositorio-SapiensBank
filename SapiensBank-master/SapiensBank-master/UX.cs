using static System.Console ;

public class UX
{
    private readonly Banco _banco;
    private readonly string _titulo;

    public UX(string titulo, Banco banco)
    {
        _titulo = titulo;
        _banco = banco;
    }

    public void Executar()
    {
        CriarTitulo(_titulo);
        WriteLine(" [1] Criar Conta");
        WriteLine(" [2] Listar Contas");
        WriteLine(" [3] Efetuar Saque");
        WriteLine(" [4] Efetuar Depósito");
        WriteLine(" [5] Aumentar Limite");
        WriteLine(" [6] Diminuir Limite");
        WriteLine(" [7] Deletar Conta");

        ForegroundColor = ConsoleColor.Red;
        WriteLine("\n [9] Sair");
        ForegroundColor = ConsoleColor.White;

        CriarLinha();
        ForegroundColor = ConsoleColor.Yellow;
        Write(" Digite a opção desejada: ");
        var opcao = ReadLine() ?? "";
        ForegroundColor = ConsoleColor.White;

        switch (opcao)
        {
            case "1": CriarConta(); break;
            case "2": MenuListarContas(); break;
            case "3": MenuSaque(); break;
            case "4": MenuDeposito(); break;
            case "5": MenuAumentarLimite(); break;
            case "6": MenuDiminuirLimite(); break;
            case "7": MenuDeletarConta(); break;
        }

        if (opcao != "9")
        {
            Executar();
        }

        _banco.SaveContas();
    }

    private void CriarConta()
    {
        CriarTitulo(_titulo + " - Criar Conta");
        Write(" Numero:  ");
        var numero = Convert.ToInt32(ReadLine());
        Write(" Cliente: ");
        var cliente = ReadLine() ?? "";
        Write(" CPF:     ");
        var cpf = ReadLine() ?? "";
        Write(" Senha:   ");
        var senha = ReadLine() ?? "";
        Write(" Limite:  ");
        var limite = Convert.ToDecimal(ReadLine());

        var conta = new Conta(numero, cliente, cpf, senha, limite);
        _banco.Contas.Add(conta);

        CriarRodape("Conta criada com sucesso!");
    }

    private void MenuListarContas()
    {
        CriarTitulo(_titulo + " - Listar Contas");
        foreach (var conta in _banco.Contas)
        {
            WriteLine($" Conta: {conta.Numero} - {conta.Cliente}");
            WriteLine($" Saldo: {conta.Saldo:C} | Limite: {conta.Limite:C}");
            WriteLine($" Saldo Disponível: {conta.SaldoDisponível:C}\n");
        }
        CriarRodape();
    }

    private void MenuSaque()
    {
        CriarTitulo(_titulo + " - Efetuar Saque");
        Write(" Número da conta: ");
        if (!int.TryParse(ReadLine(), out int numero)) { CriarRodape("Número inválido!"); return; }

        Write(" Valor do saque: ");
        if (!decimal.TryParse(ReadLine(), out decimal valor)) { CriarRodape("Valor inválido!"); return; }

        var sucesso = _banco.Sacar(numero, valor);

        if (sucesso)
            CriarRodape("Saque realizado com sucesso!");
        else
            CriarRodape("Falha ao sacar. Verifique saldo e limite.");
    }

    private void MenuDeposito()
    {
        CriarTitulo(_titulo + " - Efetuar Depósito");
        Write(" Número da conta: ");
        if (!int.TryParse(ReadLine(), out int numero)) { CriarRodape("Número inválido!"); return; }

        Write(" Valor do depósito: ");
        if (!decimal.TryParse(ReadLine(), out decimal valor)) { CriarRodape("Valor inválido!"); return; }

        var sucesso = _banco.Depositar(numero, valor);

        if (sucesso)
            CriarRodape("Depósito realizado com sucesso!");
        else
            CriarRodape("Falha ao depositar.");
    }

    private void MenuAumentarLimite()
    {
        CriarTitulo(_titulo + " - Aumentar Limite");
        Write(" Número da conta: ");
        if (!int.TryParse(ReadLine(), out int numero)) { CriarRodape("Número inválido!"); return; }

        Write(" Valor do aumento: ");
        if (!decimal.TryParse(ReadLine(), out decimal valor)) { CriarRodape("Valor inválido!"); return; }

        var sucesso = _banco.AumentarLimite(numero, valor);

        if (sucesso)
            CriarRodape("Limite aumentado com sucesso!");
        else
            CriarRodape("Falha ao aumentar limite.");
    }

    private void MenuDiminuirLimite()
    {
        CriarTitulo(_titulo + " - Diminuir Limite");
        Write(" Número da conta: ");
        if (!int.TryParse(ReadLine(), out int numero)) { CriarRodape("Número inválido!"); return; }

        Write(" Valor da redução: ");
        if (!decimal.TryParse(ReadLine(), out decimal valor)) { CriarRodape("Valor inválido!"); return; }

        var sucesso = _banco.DiminuirLimite(numero, valor);

        if (sucesso)
            CriarRodape("Limite diminuído com sucesso!");
        else
            CriarRodape("Falha ao diminuir limite.");
    }

    private void MenuDeletarConta()
    {
        CriarTitulo(_titulo + " - Deletar Conta");

        Write(" Número da conta: ");
        if (!int.TryParse(ReadLine(), out int numero)) { CriarRodape("Número inválido!"); return; }

        Write(" Confirmar exclusão? (s/n): ");
        var resposta = ReadLine()?.ToLower();

        if (resposta != "s")
        {
            CriarRodape("Operação cancelada.");
            return;
        }

        var sucesso = _banco.DeletarConta(numero);

        if (sucesso)
            CriarRodape("Conta deletada com sucesso!");
        else
            CriarRodape("Conta não encontrada.");
    }

    private void CriarLinha()
    {
        WriteLine("-------------------------------------------------");
    }

    private void CriarTitulo(string titulo)
    {
        Clear();
        ForegroundColor = ConsoleColor.White;
        CriarLinha();
        ForegroundColor = ConsoleColor.Yellow;
        WriteLine(" " + titulo);
        ForegroundColor = ConsoleColor.White;
        CriarLinha();
    }

    private void CriarRodape(string? mensagem = null)
    {
        CriarLinha();
        ForegroundColor = ConsoleColor.Green;
        if (mensagem != null)
            WriteLine(" " + mensagem);
        Write(" ENTER para continuar");
        ForegroundColor = ConsoleColor.White;
        ReadLine();
    }
}
