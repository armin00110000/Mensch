using System;








using Mensch.Controllers;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var controller = new MainControllers();
            controller.Start();
            Console.ReadLine();
        }
    }
}