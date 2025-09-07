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
            float bTriangle, hTriangle, aTriangle;
            int year;
            float n1, n2, adition, substract, multiplication, divide, mod;
            int symbol=-1;
            int option=-1;
            while (option != 4)
            {
                Console.WriteLine("Escoge una opcion:");
                Console.WriteLine("0: Area y perimetro del rectangulo");
                Console.WriteLine("1: Area del triangulo");
                Console.WriteLine("2: Determinar si el año es bisiesto");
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
                    case 1:
                        Console.WriteLine("Inserte la base del triangulo");
                        bTriangle = float.Parse(Console.ReadLine());
                        Console.WriteLine("Inserte la altura del triangulo");
                        hTriangle = float.Parse(Console.ReadLine());
                        aTriangle = (bTriangle * hTriangle) / 2;
                        Console.WriteLine($"El area del triangulo es: {aTriangle}");
                        break;
                    case 2:
                        Console.WriteLine("Escriba el año que desse analizar");
                        year = int.Parse(Console.ReadLine());
                        if (year % 4 == 0)
                        {
                            if (year % 100 == 0)
                            {
                                if (year % 400 == 0)
                                {
                                    Console.WriteLine($"El {year} es bisiesto");
                                }
                                else
                                {
                                    Console.WriteLine($"El {year} no es bisiesto");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"El {year} no es bisiesto");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"El {year} no es bisiesto");
                        }
                        break;
                    case 3:
                        symbol = -1;
                        while (symbol!=6)
                        {
                            Console.WriteLine("Escoge una operacion:");
                            Console.WriteLine("1: Suma");
                            Console.WriteLine("2: Resta");
                            Console.WriteLine("3: Multiplicacion");
                            Console.WriteLine("4: Division");
                            Console.WriteLine("5: Modulo");
                            Console.WriteLine("6: Salir");
                            Console.WriteLine("Si escoge otro simbolo le saldra error");
                            symbol = int.Parse(Console.ReadLine());
                            if (symbol == 6)
                            {
                                Console.WriteLine("Salir de la calculadora");
                                break;
                            }
                            Console.WriteLine("Escriba el primer numero");
                            n1 = int.Parse(Console.ReadLine());
                            Console.WriteLine("Escriba el segundo numero");
                            n2 = int.Parse(Console.ReadLine());
                            switch (symbol)
                            {
                                case 1:
                                    adition = n1 + n2;
                                    Console.WriteLine($"La suma del {n1} y el {n2} es: {adition}");
                                    break;
                                case 2:
                                    substract = n1 - n2;
                                    Console.WriteLine($"La resta del {n1} y el {n2} es: {substract}");
                                    break;
                                case 3:
                                    multiplication = n1 * n2;
                                    Console.WriteLine($"La multiplicacion del {n1} y el {n2} es: {multiplication}");
                                    break;
                                case 4:
                                    divide = n1 / n2;
                                    Console.WriteLine($"La division del {n1} y el {n2} es: {divide}");
                                    break;
                                case 5:
                                    mod = n1 % n2;
                                    Console.WriteLine($"El modulo del {n1} y el {n2} es: {mod}");
                                    break;
                                default:
                                    Console.WriteLine("Operacion incorrecta");
                                    break;
                             
                            }
                        }
                        break;
                    case 4:
                        Console.WriteLine("Salir del programa");
                        break;
                    default:
                        Console.WriteLine("Opcion invalida");
                        break;
                }
            }
        }
    }
}
