using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Herencia.Clases;

namespace Herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Empleado empleado = new Empleado(1, "0929174456", "Carmen Beatriz", "Quijije Cumbicos", 35, "Canelita Pasión", "Asesor Telemarketing", 500);
            Console.WriteLine("ID :" + empleado.Id);
            Console.WriteLine("Cédula :" + empleado.Cedula);
            Console.WriteLine("Nombres :" + empleado.Nombres);
            Console.WriteLine("Apellidos :" + empleado.Apellidos);
            Console.WriteLine("Edad :" + empleado.Edad);
            Console.WriteLine("Color :" + empleado.Color);
            Console.WriteLine("Cargo :" + empleado.Cargo);
            Console.WriteLine("Salario :" + empleado.Salario);
            Console.WriteLine();
            Console.ReadKey();

            Estudiante estudiante = new Estudiante(2, "0929174456", "Carmen Beatriz", "Quijije Cumbicos", 35, "Canelita Pasión", "Desarrollo de Software", 8.5m);
            Console.WriteLine("ID :" + estudiante.Id);
            Console.WriteLine("Cédula :" + estudiante.Cedula);
            Console.WriteLine("Nombres :" + estudiante.Nombres);
            Console.WriteLine("Apellidos :" + estudiante.Apellidos);
            Console.WriteLine("Edad :" + estudiante.Edad);
            Console.WriteLine("Color :" + estudiante.Color);
            Console.WriteLine("Carrera :" + estudiante.Carrera);
            Console.WriteLine("Promedio :" + estudiante.Promedio);
        }
    }
}