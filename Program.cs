Console.WriteLine("Digite o primeiro número:");
double num1 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o segundo número:");
double num2 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a operação (+, -, *, /):");
string operacao = Console.ReadLine();

switch (operacao)
{
    case "+":
        Console.WriteLine("Resultado: " + (num1 + num2));
        break;
    case "-":
        Console.WriteLine("Resultado: " + (num1 - num2));
        break;
    case "*":
        Console.WriteLine("Resultado: " + (num1 * num2));
        break;
    case "/":
        Console.WriteLine("Resultado: " + (num1 / num2));
        break;
    default:
        Console.WriteLine("Operação inválida.");
        break;
}
Console.WriteLine("");

Console.WriteLine("""
    1 - Manhã
    2 - Tarde
    3 - Noite
 
    Que momento do dia é agora?
    """);
int momento = int.Parse(Console.ReadLine());

Console.WriteLine("Qual o seu nome? ");
string nome = Console.ReadLine();

switch (momento)
{
    case 1:
        Console.WriteLine($"Bom dia, {nome}");
        break;
    case 2:
        Console.WriteLine($"Boa tarde, {nome}");
        break;
    case 3:
        Console.WriteLine($"Boa noite, {nome}");
        break;
    default:
        Console.WriteLine("Entrada inválida");
        break;
}
Console.WriteLine("");

Console.WriteLine("Digite o código de recompensa (DOBRAR, CURAR, OURO, ESPECIAL):");
string codigo = Console.ReadLine();

string mensagem = codigo switch
{
    "DOBRAR" => "Você ganhou 2x EXP por 1 hora!",
    "CURAR" => "Poção de cura adquirida!",
    "OURO" => "+1000 moedas de ouro!",
    "ESPECIAL" => "Item lendário desbloqueado!",
    _ => "Recompensa indisponível."
};

Console.WriteLine(mensagem);
Console.WriteLine("");

Console.WriteLine("Digite o código do livro: ");
int codigo1 = int.Parse(Console.ReadLine());

switch (codigo1 / 100)
{
    case 1:
        Console.WriteLine("Ficção Científica");
        break;
    case 2:
        Console.WriteLine("Literatura Clássica");
        break;
    case 3:
        Console.WriteLine("Fantasia");
        break;
    case 4:
        Console.WriteLine("Romance");
        break;
    case 5:
        Console.WriteLine("Suspense/Mistério");
        break;
    case 6:
        Console.WriteLine("Não Ficção");
        break;
    case 7:
        Console.WriteLine("Biografias/Memórias");
        break;
    case 8:
        Console.WriteLine("Distopia");
        break;
    case 9:
        Console.WriteLine("Infantojuvenil");
        break;
    default:
        Console.WriteLine("Código inexistente");
        break;
}
Console.WriteLine("");

string ADMIN_USER = "Admin";

Console.WriteLine("Sistema de Autenticação");
Console.WriteLine("-----------------------");
Console.Write("Digite seu nome de usuário: ");

string username = Console.ReadLine();

if (username == ADMIN_USER)
{
    Console.WriteLine($"Bem-vindo, {username}!");
}

else
{
    Console.WriteLine("Usuário não cadastrado.");
    Console.WriteLine("Opções disponíveis:");
    Console.WriteLine("[1] Cadastrar novo usuário");
    Console.WriteLine("[2] Acessar como convidado");
    Console.WriteLine("[3] Sair");

    int opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.WriteLine($"Novo usuário '{username}' cadastrado com sucesso!");
            break;

        case 2:
            Console.WriteLine("Acesso concedido como convidado.");
            break;

        case 3:
            Console.WriteLine("Saindo do sistema...");
            Environment.Exit(0);
            break;

        default:
            Console.WriteLine("Opção inválida. O sistema será encerrado.");
            break;
    }
}