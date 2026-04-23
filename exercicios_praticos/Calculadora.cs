namespace exercicios_praticos;

internal static class Calculadora
{
    

    public static void Adicionar(double valor1, double valor2) => Console.WriteLine(valor1 + valor2);

    public static void Subtrair(double valor1, double valor2) => Console.WriteLine(valor1 - valor2);

    public static void Dividir(double valor1, double valor2)
    {
        if (valor2 == 0)
        {
            Console.WriteLine("Não é possível dividir por zero");
            return;
        }

        Console.WriteLine(valor1 / valor2);
    }

    public static void Multiplicar(double valor1, double valor2)
    {
        if (valor1 == 0 || valor2 == 0)
        {
            Console.WriteLine(0);
            return;
        } 

        Console.WriteLine(valor1 * valor2);
    }


    public static void Média(double valor1, double valor2)
    {
        Console.WriteLine((valor1 + valor2) / 2);
    }
}
