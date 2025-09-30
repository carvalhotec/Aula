using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Pessoa
{
    // Propriedades da classe
    public string Nome { get; set; }
    public int Idade { get; set; }

    // Construtor da classe
    public Pessoa(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Criando o objeto já com nome e idade
        Pessoa pessoa1 = new Pessoa("João", 25);

        // Mostrando os dados no console
        Console.WriteLine($"Nome: {pessoa1.Nome}");
        Console.WriteLine($"Idade: {pessoa1.Idade}");

        // Mantém o console aberto
        Console.ReadLine();
    }
}