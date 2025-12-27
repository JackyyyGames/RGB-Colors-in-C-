/*******************************************************
 * Project   : Color-Class
 * File      : Program.cs
 * Author    : Jakob Kitting-Muhr
 * Created   : 10.11.2025
 * Purpose   : Aufruf der Methoden
 *             
 * 
 * Input     : ---
 * Output    : ----
 * 
 * Notes     : Aufruf von Methoden
 *******************************************************/
using System;
using RGB;

namespace program00
{
    class Program
    {
        public static void Main()
        {

            Color red = new Color(1, 0, 0);
            Console.WriteLine(red);
            red.ShowExample();
            Color semi_blue = new Color(0, 0, 1, 0.5f);
            Console.WriteLine(semi_blue);
            semi_blue.ShowExample();
            Color mischung1 = new Color(0.4f, 0.6f, 0);
            Console.WriteLine(mischung1);
            mischung1.ShowExample();
        }
    }
}
