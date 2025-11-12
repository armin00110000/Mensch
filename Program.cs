using System;








using Mensch.Controllers;

namespace Mensch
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