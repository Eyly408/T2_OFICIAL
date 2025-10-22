using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2_MatrículaAlumnos
{
    internal class Program
    {
        static void Main(string[] args)
        {

            {

                int opcion;

                int creditos = 0;

                int total = 0;



                do

                {
                    Console.ForegroundColor = ConsoleColor.Green;

                    Console.WriteLine("------ MENU DE CURSOS ------");

                    Console.WriteLine("1. Fundamentos de algoritmos (5)");

                    Console.WriteLine("2. Fundamentos de programacion (5)");

                    Console.WriteLine("3. Introduccion a la Ingenieria de Sistemas Computacionales (3)");

                    Console.WriteLine("4. Estructura de Datos (7)");

                    Console.WriteLine("5. Gestion de base de datos (5)");

                    Console.WriteLine("0. Salir");
                    
                    Console.ResetColor();
                    
                    Console.WriteLine("Total actual de creditos: " + total);

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("Seleccione una opcion: ");
                    Console.ResetColor ();

                    opcion = int.Parse(Console.ReadLine());



                    switch (opcion)

                    {

                        case 1:

                            creditos = 5;

                            break;

                        case 2:

                            creditos = 5;

                            break;

                        case 3:

                            creditos = 3;

                            break;

                        case 4:

                            creditos = 7;

                            break;

                        case 5:

                            creditos = 5;

                            break;

                        case 0:

                            Console.WriteLine("Saliendo del sistema");

                            break;

                        default:

                            Console.WriteLine("Opcion no valida.");

                            creditos = 0;

                            break;

                    }

                    Console.Clear();

                    if (opcion >= 1 && opcion <= 5)

                    {

                        if (total + creditos <= 22)

                        {

                            total= total + creditos; //total+= créditos

                            Console.WriteLine("Matriculado. Total actual: " + total);

                        }

                        else

                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("No tienes créditos suficientes.");
                            Console.ResetColor();
                        }

                    }



                } while (opcion != 0);



                Console.WriteLine($"Matricula finalizada con {total} creditod");

            }

        }
    }
}







