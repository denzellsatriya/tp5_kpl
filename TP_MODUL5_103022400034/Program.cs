using System;
namespace TP_MODUL5_103022400034
{
    public class HaloGeneric
    {
        public void SapaUser<T>(T input)
        {
            Console.WriteLine($"Halo user {input}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric halo = new HaloGeneric();
            Console.Write("Input nama : ");
            string nama=Console.ReadLine();
            halo.SapaUser(nama);
        }
    }
}