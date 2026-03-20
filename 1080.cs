using System;

namespace _1080
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int posicao = 0;
            int maior = int.MinValue;

            for (int i = 1; i <= 100; i++)
            {
                Console.Write("Digite um número: ");
                int numero = int.Parse(Console.ReadLine());

                if (numero > maior)
                {
                    maior = numero;
                    posicao = i;
                }
            }
            Console.WriteLine("Maior: " + maior);
            Console.WriteLine("Posição: " + posicao);
            Console.ReadLine();
        }
    }
}