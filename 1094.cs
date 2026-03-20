using System;

namespace _1094
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CADA VALOR DEVE SER UMA LINHA SEPARADA, E CONTENDO LETRAS MAIUSCULAS");
            int n = int.Parse(Console.ReadLine());
            int coelhos = 0;
            int ratos = 0;
            int sapos = 0;
            for (int i = 0; i < n; i++)
            {
      
                int quantidade = int.Parse(Console.ReadLine());
                string tipo = Console.ReadLine();

                if (tipo == "C")
                {
                    coelhos = coelhos + quantidade;
                }
                else if (tipo == "R")
                {
                    ratos = ratos + quantidade;
                }
                else if (tipo == "S")
                {
                    sapos = sapos + quantidade;
                }
            }

            int total = coelhos + ratos + sapos;

            double percCoelhos = (double)coelhos / total * 100;
            double percRatos = (double)ratos / total * 100;
            double percSapos = (double)sapos / total * 100;

            Console.WriteLine("Total: " + total + " cobaias");
            Console.WriteLine("Total de coelhos: " + coelhos);
            Console.WriteLine("Total de ratos: " + ratos);
            Console.WriteLine("Total de sapos: " + sapos);
            Console.WriteLine("Percentual de coelhos: " + percCoelhos.ToString("F2") + " %");
            Console.WriteLine("Percentual de ratos: " + percRatos.ToString("F2") + " %");
            Console.WriteLine("Percentual de sapos: " + percSapos.ToString("F2") + " %");
        }
    }
}