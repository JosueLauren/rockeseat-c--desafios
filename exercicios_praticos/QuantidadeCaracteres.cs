namespace exercicios_praticos;

internal static class QuantidadeCaracteres
{

    public static void QtdCaracteres(string palavra)
    {
        var qtdChar = 0;
        var qtdEspacos = 0;

        foreach (var c in palavra) {

            if (c == ' ') {
                qtdEspacos++;
                continue;
            }

            qtdChar++;
        }

        Console.WriteLine($"Essa palavra tem {qtdChar} caracteres e {qtdEspacos} espaçoes");

    }

}
