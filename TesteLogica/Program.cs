using System.Globalization;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Informe o código do aluno (ou 0 para sair): ");
            int codigo = int.Parse(Console.ReadLine());

            if (codigo == 0)
            {
                break;
            }

            Console.Write("Informe a nota 1: ");
            double n1 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Informe a nota 2: ");
            double n2 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Informe a nota 3: ");
            double n3 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double mediaPonderada;

            if (n1 >= n2 && n1 >= n3)
            {
                mediaPonderada = ((n1 * 4) + (n2 * 3) + (n3 * 3)) / 10.0;
            }
            else if (n2 >= n1 && n2 >= n3)
            {
                mediaPonderada = ((n2 * 4) + (n1 * 3) + (n3 * 3)) / 10.0;
            }
            else
            {
                mediaPonderada = ((n3 * 4) + (n1 * 3) + (n2 * 3)) / 10.0;
            }

            string situacao = mediaPonderada >= 6.0 ? "APROVADO" : "REPROVADO";

            Console.WriteLine("\n-----------------------------");
            Console.WriteLine($"Código do Aluno: {codigo}");
            Console.WriteLine($"Notas: {n1:F2}, {n2:F2}, {n3:F2}");
            Console.WriteLine($"Média Ponderada: {mediaPonderada:F2}");
            Console.WriteLine($"Situação: {situacao}");
            Console.WriteLine("-----------------------------\n");
        }

        Console.WriteLine("Programa finalizado.");
    }
}