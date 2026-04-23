namespace exercicios_praticos;

internal class FullName
{
    public string Nome { get; set; }
    public string Sobrenome { get; set; }

    public FullName(string nome, string sobrenome)
    {
        Nome = nome;
        Sobrenome = sobrenome;
    }


    public void NomeCompleto() => Console.WriteLine($"{Nome} {Sobrenome}");
}
