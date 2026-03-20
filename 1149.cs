namespace _1149
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] partes = Console.ReadLine().Split(' ');
            int a = int.Parse(partes[0]);
            int n = int.Parse(partes[1]);

            int indice = 2;

            while (n <= 0)
            {
                n = int.Parse(partes[indice]);
                indice = indice + 1;
            }

            int soma = 0;

            for (int i = 0; i <= n - 1; i++)
            {
                soma = soma + (a + i);
            }

            Console.WriteLine(soma);
        }
    }
}