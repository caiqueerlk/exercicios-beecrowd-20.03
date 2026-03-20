namespace _1156
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double s = 0;
            int numerador = 1;
            int denominador = 1;

            for (int i = 1; i <= 20; i++)
            {
                s = s + (double)numerador / denominador;
                numerador = numerador + 2;
                denominador = denominador + 2;
            }

            Console.WriteLine(s.ToString("F2").Replace(",", "."));
        }
    }
}