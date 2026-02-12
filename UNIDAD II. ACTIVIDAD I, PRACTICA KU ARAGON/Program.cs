using System;
using System.Collections.Generic;

namespace UNIDAD II. ACTIVIDAD I. PRACTICA KU ARAGON
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidadPersonas = 0, edadPersona;
            string nombrePersona;

            //VALIDACIÓN DE CANTIDAD DE PERSONAS
            do
            {
                Console.Write("Ingresa la cantidad de personas a clasificar: ");
            }
            while (!int.TryParse(Console.ReadLine(), out cantidadPersonas) || cantidadPersonas < 1);

            //CASO ESPECIAL: UNA PERSONA
            if (cantidadPersonas == 1)
            {
                Console.Write("Ingresa el nombre de la persona: ");
                nombrePersona = Console.ReadLine();

                //Validación edad
                while (true)
                {
                    Console.Write("Ingresa la edad de la persona: ");
                    if (int.TryParse(Console.ReadLine(), out edadPersona))
                        break;

                    Console.WriteLine("Edad inválida. Intenta nuevamente.");
                }

                if (edadPersona >= 18)
                {
                    Console.WriteLine(nombrePersona + " es mayor de edad");
                }
                else
                {
                    Console.WriteLine(nombrePersona + " es menor de edad");
                }
            }
            else
            {
                //LISTA GENERAL
                List<string> nombresGenerales = new List<string>();
                List<int> edadesGenerales = new List<int>();

                List<string> nombresPersonasMayores = new List<string>();
                List<int> edadesPersonasMayores = new List<int>();

                List<string> nombresPersonasMenores = new List<string>();
                List<int> edadesPersonasMenores = new List<int>();

                for (int i = 1; i <= cantidadPersonas; i++)
                {
                    Console.Write("Ingresa el nombre de la persona " + i + ": ");
                    nombrePersona = Console.ReadLine();

                    // Validación edad
                    while (true)
                    {
                        Console.Write("Ingresa la edad de la persona " + i + ": ");
                        if (int.TryParse(Console.ReadLine(), out edadPersona))
                            break;

                        Console.WriteLine("Edad inválida. Intenta nuevamente.");
                    }

                    //Guardar en lista general
                    nombresGenerales.Add(nombrePersona);
                    edadesGenerales.Add(edadPersona);

                    //Clasificación
                    if (edadPersona >= 18)
                    {
                        nombresPersonasMayores.Add(nombrePersona);
                        edadesPersonasMayores.Add(edadPersona);
                    }
                    else
                    {
                        nombresPersonasMenores.Add(nombrePersona);
                        edadesPersonasMenores.Add(edadPersona);
                    }
                }

                //MOSTRAR LISTA GENERAL
                Console.WriteLine("\n--- LISTA GENERAL ---");
                for (int i = 0; i < nombresGenerales.Count; i++)
                {
                    Console.WriteLine(nombresGenerales[i] + " -- " + edadesGenerales[i]);
                }

                //MOSTRAR MAYORES (solo si hay datos)
                if (nombresPersonasMayores.Count > 0)
                {
                    Console.WriteLine("\n--- PERSONAS MAYORES DE EDAD ---");
                    for (int i = 0; i < nombresPersonasMayores.Count; i++)
                    {
                        Console.WriteLine(nombresPersonasMayores[i] + " -- " + edadesPersonasMayores[i]);
                    }
                }

                //MOSTRAR MENORES (solo si hay datos)
                if (nombresPersonasMenores.Count > 0)
                {
                    Console.WriteLine("\n--- PERSONAS MENORES DE EDAD ---");
                    for (int i = 0; i < nombresPersonasMenores.Count; i++)
                    {
                        Console.WriteLine(nombresPersonasMenores[i] + " -- " + edadesPersonasMenores[i]);
                    }
                }
            }
        }
    }
}