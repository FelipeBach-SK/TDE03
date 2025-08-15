double saldo = 1000.00;
int resultado;
do
{
    Console.WriteLine("Bem-vindo ao nosso sistema de caixa eletronico");
    Console.WriteLine("Digite a opção desejada");
    Console.WriteLine("1-Ver saldo");
    Console.WriteLine("2-Sacar");
    Console.WriteLine("3-Depositar");
    Console.WriteLine("4-Sair");
    resultado = Convert.ToInt32(Console.ReadLine());
    switch (resultado)
    {
        case 1:
            Console.WriteLine($"Seu saldo é de: {saldo}");
            break;

        case 2:
            Console.WriteLine("Quanto deseja sacar?");
            double saque = Convert.ToDouble(Console.ReadLine());
            if (saldo < saque)
            {
                Console.WriteLine("Saldo indisponivel");
            }
            else
            {
                saldo -= saque;
                Console.WriteLine($"Saque realizado seu saldo atual é: {saldo}");
            }
            break;

        case 3:
            Console.WriteLine("Qual valor deseja depositar?");
            double deposito = Convert.ToDouble(Console.ReadLine());
            if (deposito < 0)
            {
                Console.WriteLine("Não é posivel depositar valores negativos");
            }
            else
            {
                saldo += deposito;
            }
            break;

        case 4:
            Console.WriteLine("Tchau!");
            break;

        default:
            Console.WriteLine("Digite uma opção valida!");
            break;
    }
} while (resultado != 4);