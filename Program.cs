using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller3DJP252
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float bRectangle, hRectangle, aRectangulo, perimetro;
            int bTriangle;

            int option;
            Console.WriteLine("Escoge una opcion:");
            Console.WriteLine("0: Area y perimetro del rectangulo");
            Console.WriteLine("1: Area del triangulo");
            Console.WriteLine("2: Año bisiesto");
            Console.WriteLine("3: Calculadora");
            Console.WriteLine("4: Salir de consola");
            option = int.Parse(Console.ReadLine());

            switch (option)
            {
                case 0:
                    Console.WriteLine("Inserte la base del rectangulo");
                    bRectangle = float.Parse(Console.ReadLine());
                    Console.WriteLine("Inserte la altura del rectangulo");
                    hRectangle = float.Parse(Console.ReadLine());
                    aRectangulo = bRectangle * hRectangle;
                    perimetro = (2 * bRectangle) + (2 * hRectangle);
                    Console.WriteLine($"El area del rectangulo es: {aRectangulo}");
                    Console.WriteLine($"El perimetro del rectangulo es: {perimetro}");
                    break;
            }
        }
    }
}
