class Program
{
    static int i;

    static Program()
    {
        Console.WriteLine("I am static constructor" + i);
    }

    static void Main(string[] args)
    {
        Program ob = new Program();

        Console.ReadLine();
    }
}