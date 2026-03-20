namespace _1142
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            int numero = 1;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(numero + " " + (numero + 1) + " " + (numero + 2) + " PUM");
                numero = numero + 4;
            }
        }
    }
}