using System;

class Pessoas
{
    public string Nome;
    public int Idade;
}

class Programa
{
    static void Main()
    {
        Console.WriteLine("Qual seu nome:");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite sua idade:");
        int idade = int.Parse(Console.ReadLine());

        Pessoas p = new Pessoas();

        p.Nome = nome;
        p.Idade = idade;

        Console.WriteLine("Nome: " + p.Nome);
        Console.WriteLine("Idade: " + p.Idade);
    }
}