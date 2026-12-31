namespace copy_constructor
{
    class Program
    {
        int i;

        public Program(int a)
        {
            i = a;
            Console.WriteLine("original" + i);
        }

        public Program(Program ob)
        {
            i = ob.i;
            Console.WriteLine("copy" + i);
        }

        static void Main(string[] args)
        {
            Program ob = new Program(60);
            Program ob1 = new Program(ob);

            Console.WriteLine();
        }
    }
}