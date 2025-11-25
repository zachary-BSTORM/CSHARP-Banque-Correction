namespace ExceptionsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int value = int.Parse(Console.ReadLine());
            }
            catch (MonException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
