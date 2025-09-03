using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea1Taller3D
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SeleccionarFigura();
        }

        static void SeleccionarFigura()
        {
            // Instanciar las clases
            Circulo circulo = new Circulo();
            Rectangulo rectangulo = new Rectangulo();
            Triangulo triangulo = new Triangulo();

            Console.WriteLine("Selecciona que Figura deseas operar: Circulo, Rectangulo o Triangulo");
            string Text = Console.ReadLine();
            switch (Text)
            {
                case "Circulo":
                    Console.WriteLine("Cuanto es el radio de tu circulo?");
                    string text_radio = Console.ReadLine();
                    int radio = int.Parse(text_radio);
                    float AreaTotal = circulo.AreaDeCirculo(radio);

                    Console.Beep();
                    Console.WriteLine("El Area del Circulo es: " + AreaTotal);

                    Continuar();

                    break;
                case "Rectangulo":
                    Console.WriteLine("Cuanto es la base de tu rectangulo?");
                    string text_base = Console.ReadLine();
                    float b = float.Parse(text_base);

                    Console.WriteLine("Cuanto es la altura de tu rectangulo?");
                    string text_altura = Console.ReadLine();
                    float h = float.Parse(text_altura);

                    float AreaRectangulo = rectangulo.AreaDeRectangulo(b, h);

                    Console.Beep();
                    Console.WriteLine("El Area del Rectangulo es: " + AreaRectangulo);

                    Continuar();

                    break;
                case "Triangulo":
                    Console.WriteLine("Cuanto es la base de tu triangulo?");
                    string text_base_t = Console.ReadLine();
                    float b_t = float.Parse(text_base_t);

                    Console.WriteLine("Cuanto es la altura de tu triangulo?");
                    string text_altura_t = Console.ReadLine();
                    float h_t = float.Parse(text_altura_t);

                    float AreaTriangulo = triangulo.AreaDeTriangulo(b_t, h_t);

                    Console.Beep();
                    Console.WriteLine("El Area del Triangulo es: " + AreaTriangulo);

                    Continuar();
                    break;

                default:
                    Console.Beep();
                    Console.BackgroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("No seleccionaste ninguna figura valida!");
                    Console.BackgroundColor = ConsoleColor.Black;
                    SeleccionarFigura();
                break;
            }
        }

        static void Continuar()
        {
            Console.WriteLine("Desea Continuar? (Si/No)");
            string text_temp = Console.ReadLine();
            switch (text_temp)
            {
                case "Si":
                    Console.Clear();
                    Console.Beep();
                    SeleccionarFigura();
                    break;
                case "No":
                    Console.WriteLine("Gracias por usar el programa!");
                    break;
                default:
                    Console.WriteLine("No seleccionaste una opcion valida, Saliendo del programa...");
                    break;
            }
        }
    }
}
