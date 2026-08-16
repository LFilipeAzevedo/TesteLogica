class Program
{
    static void Main()
    {
        int totalAte2000 = 0;
        int totalGeral = 0;
        char continuar;

        do
        {
            Console.Write("Informe o valor do veículo: ");
            double valorVeiculo = double.Parse(Console.ReadLine());

            Console.Write("Informe o ano do veículo: ");
            int ano = int.Parse(Console.ReadLine());

            double percentualDesconto;

            if (ano <= 2000)
            {
                percentualDesconto = 0.12;
                totalAte2000++;
            }
            else
            {
                percentualDesconto = 0.07;
            }

            double valorDesconto = valorVeiculo * percentualDesconto;
            double valorFinal = valorVeiculo - valorDesconto;

            Console.WriteLine($"Valor do desconto: R$ {valorDesconto:F2}");
            Console.WriteLine($"Valor a ser pago: R$ {valorFinal:F2}\n");

            totalGeral++;

            Console.Write("Deseja continuar calculando? (S/N): ");
            continuar = char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine("\n");

        } while (continuar != 'N');

        Console.WriteLine("=== Resumo Final ===");
        Console.WriteLine($"Total de carros até o ano 2000 : {totalAte2000}");
        Console.WriteLine($"Total geral de carros processados : {totalGeral}");
    }
}