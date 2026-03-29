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
    public class DataGeneric<T>
    {
        private T data;
        public DataGeneric(T data)
        {
            this.data = data;
        }
        public void PrintData()
        {
            Console.WriteLine($"Data yang tersimpan adalah:{this.data}");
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
            DataGeneric<string> nim = new DataGeneric<string>("103022400034");
            nim.PrintData();
        }
    }
}