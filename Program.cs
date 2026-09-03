using System;

namespace RandomNumberC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            MainMenu menu = new MainMenu();
            menu.Show();
        }
    }
}

