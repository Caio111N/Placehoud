using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int idade = 32;
            double saldo = 10.35784;
            string nome = "Maria";

            Console.WriteLine("{0} tem {1} anos e tem saldo igual a {2:F2} reais", nome, idade, saldo);
            //placehouder lugar para entrar a variavel

            Console.WriteLine($"{nome} tem {idade} anos e tem saldo igual a {saldo:F2} reais"); //interpolação

            Console.WriteLine(nome + "tem " + idade + " anos e tem saldo igual a " + saldo.ToString("F2") + "reais"); //concatenação

        }
    }
}   