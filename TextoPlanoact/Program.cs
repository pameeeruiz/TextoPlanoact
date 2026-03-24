using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace TextoPlanoact
{
    /// <summary>
    /// Gutierrez Ruiz Evelyn Pamela 24-03-2026
    /// Este programa permite al usuario ingresar 5 lineas de texto, las cuales se guardan en un archivo de texto llamado "registro.txt". 
    /// Luego, el programa lee el contenido del archivo y lo muestra en la consola. Al finalizar, se muestra un mensaje indicando que el proceso ha finalizado
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            string archivo = "registro.txt";
            File.WriteAllText(archivo, "Hola");

            Console.WriteLine("Datos\n");
            for (int i = 1; i <=5;  i++)
            {
                Console.WriteLine("Ingresa la linea " + i + ":");
                string linea = Console.ReadLine();
                File.AppendAllText(archivo, linea + Environment.NewLine);
                Console.WriteLine("La linea se guardo\n");

            }

            Console.WriteLine("Lineas guardadas");
            string[] lineas = File.ReadAllLines(archivo);

            foreach (string linea in lineas)
            {
                Console.WriteLine(""+linea);
            }
            Console.WriteLine("\n Proceso finalizado");

        }
    }
}
