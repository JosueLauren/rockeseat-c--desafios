namespace exercicios_praticos;

internal class NameUser
{
    public string Name { get; set; }


    public NameUser(string name)
    {
        Name = name;
    }

    public void WelcomeMessage() => Console.WriteLine($"Olá, {Name}! Seja muito bem-vindo!");

}
