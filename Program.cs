// Mostrar los múltiplos de 8 hasta el valor 500. Debe aparecer en pantalla 8 - 16 - 24, etc.

using System;

namespace multiplos_8
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = 8;

            while (num <= 500)
            {
                Console.WriteLine(num);
                num = num + 8;

            }
            Console.ReadKey();
        }
    }
}