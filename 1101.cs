namespace _1101
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string linha = Console.ReadLine();

            while (linha != null)
            {
                string[] partes = linha.Split(' ');
                int m = int.Parse(partes[0]);
                int n = int.Parse(partes[1]);

                if (m <= 0 || n <= 0)
                {
                    break;
                }

                if (m > n)
                {
                    int temp = m;
                    m = n;
                    n = temp;
                }

                int soma = 0;
                string sequencia = "";

                for (int i = m; i <= n; i++)
                {
                    sequencia = sequencia + i + " ";
                    soma = soma + i;
                }

                Console.WriteLine(sequencia + "Sum=" + soma);

                linha = Console.ReadLine();
            }
        }
    }
}