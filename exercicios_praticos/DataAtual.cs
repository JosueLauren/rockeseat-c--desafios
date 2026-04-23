using System.Globalization;

namespace exercicios_praticos;

internal static class DataAtual
{
    public static void FormatoCompleto()
    {
        DateTime dataCompleto = DateTime.Now;

        Console.WriteLine(dataCompleto.ToString("dd/MM/yyyy:HH:mm:ss"));
    }

    public static void FormatoPadrao()
    {
        DateTime dataCompleto = DateTime.Now;

        Console.WriteLine(dataCompleto.ToString("dd/MM/yyyy"));
    }

    public static void Horas()
    {
        DateTime dataCompleto = DateTime.Now;

        Console.WriteLine($"{dataCompleto.ToString("HH")} Horas");
    }


    public static void FormatoPorExtenso()
    {
        DateTime dataCompleto = DateTime.Now;

        Console.WriteLine(dataCompleto.ToString("dd/MMMM/yyyy", new CultureInfo("pt-BR")));
    }




}
