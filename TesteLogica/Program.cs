using System.Globalization;

class Program
{
    static bool VerificaFinalDeSemana(DateTime data)
    {
        return data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday;
    }

    static bool VerificaFeriado(DateTime data)
    {
        if (data.Month == 5 && data.Day == 1) return true;
        if (data.Month == 4 && data.Day == 21) return true;
        if (data.Month == 4 && data.Day == 7) return true;
        return false;
    }

    static bool EhDiaNaoUtil(DateTime data)
    {
        return VerificaFinalDeSemana(data) || VerificaFeriado(data);
    }

    static DateTime ObterLimitePagamento(DateTime vencimentoOriginal)
    {
        DateTime limite = vencimentoOriginal;

        while (EhDiaNaoUtil(limite))
        {
            limite = limite.AddDays(1);
        }

        return limite;
    }

    static void Main()
    {
        Console.Write("Informe a data de vencimento original (dd/MM/yyyy): ");
        DateTime dataVencimentoOriginal = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

        Console.Write("Informe a data de pagamento (dd/MM/yyyy): ");
        DateTime dataPagamento = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

        Console.Write("Informe o valor original do boleto: ");
        decimal valorBoleto = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        const decimal JUROS_POR_DIA = 0.03m;
        const decimal VALOR_MULTA = 2.00m;

        DateTime limitePagamento = ObterLimitePagamento(dataVencimentoOriginal);

        decimal valorJuros = 0.00m;
        decimal valorMulta = 0.00m;

        if (dataPagamento > limitePagamento)
        {
            int diasAtraso = (dataPagamento - dataVencimentoOriginal).Days;
            valorJuros = diasAtraso * JUROS_POR_DIA;
            valorMulta = VALOR_MULTA;
        }

        decimal valorRecalculado = valorBoleto + valorJuros + valorMulta;

        Console.WriteLine("\n=== Recálculo do Boleto ===");
        Console.WriteLine($"Valor Original: R$ {valorBoleto:F2}");
        Console.WriteLine($"Valor Total de Juros: R$ {valorJuros:F2}");
        Console.WriteLine($"Valor da Multa: R$ {valorMulta:F2}");
        Console.WriteLine($"Valor do Boleto Recalculado: R$ {valorRecalculado:F2}");
    }
}