using System;
using System.Collections.Generic;
using System.IO;
using Veterinaria.Modelos;

// se separo la clase mascota en otro archivo
// para mantener una mejor organizacion del proyecto
// mientras que este archivo contiene la logica principal

namespace Veterinaria.App
{
    class Program
    {
        static void Main(string[] args)
        {
            // se utiliza una lista para almacenar las mascotas temporalmente
            List<Mascota> mascotas = new List<Mascota>();

            int opcion;

            do
            {
                Console.WriteLine("\nSistema de gestión de mascotas - Clínica Veterinaria");
                Console.WriteLine("1. Registrar mascota");
                Console.WriteLine("2. Listar mascotas");
                Console.WriteLine("3. Buscar mascota por nombre");
                Console.WriteLine("4. Mostrar mascota con mayor peso");
                Console.WriteLine("5. Salir");

                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    // se solicitan los datos de la mascota y luego se agregan a la lista
                    case 1:
                        Mascota mascota = new Mascota();

                        Console.Write("Nombre: ");
                        mascota.Nombre = Console.ReadLine();

                        Console.Write("Tipo: ");
                        mascota.Tipo = Console.ReadLine();

                        Console.Write("Edad: ");
                        mascota.Edad = int.Parse(Console.ReadLine());

                        Console.Write("Propietario: ");
                        mascota.Propietario = Console.ReadLine();

                        Console.Write("Peso: ");
                        mascota.Peso = double.Parse(Console.ReadLine());

                        mascotas.Add(mascota);

                        Console.WriteLine("Mascota registrada.");
                        break;

                    // se recorren todas las mascotas registradas para mostrar su informacion
                    case 2:
                        foreach (Mascota m in mascotas)
                        {
                            Console.WriteLine("\nNombre: " + m.Nombre);
                            Console.WriteLine("Tipo: " + m.Tipo);
                            Console.WriteLine("Edad: " + m.Edad);
                            Console.WriteLine("Propietario: " + m.Propietario);
                            Console.WriteLine("Peso (Kg): " + m.Peso);
                        }
                        break;

                    // se busca una mascota por nombre comparando el nombre ingresado con los registros
                    case 3:
                        Console.Write("Ingrese el nombre: ");
                        string nombre = Console.ReadLine();

                        foreach (Mascota m in mascotas)
                        {
                            if (m.Nombre.ToLower() == nombre.ToLower())
                            {
                                Console.WriteLine("\nNombre: " + m.Nombre);
                                Console.WriteLine("Tipo: " + m.Tipo);
                                Console.WriteLine("Edad: " + m.Edad);
                                Console.WriteLine("Propietario: " + m.Propietario);
                                Console.WriteLine("Peso (Kg): " + m.Peso);
                            }
                        }
                        break;

                    // se recorre la lista para encontrar la mascota que tiene el mayor peso
                    case 4:
                        if (mascotas.Count > 0)
                        {
                            Mascota mayor = mascotas[0];

                            foreach (Mascota m in mascotas)
                            {
                                if (m.Peso > mayor.Peso)
                                {
                                    mayor = m;
                                }
                            }

                            Console.WriteLine("\nMascota con mayor peso");
                            Console.WriteLine("Nombre: " + mayor.Nombre);
                            Console.WriteLine("Peso (Kg): " + mayor.Peso);
                        }
                        break;
                     
                     //se guardan los datos en un archivo de texto para conservar la informacion registrada
                    case 5:
                        StreamWriter archivo = new StreamWriter("DatosMascotas.txt");

                        foreach (Mascota m in mascotas)
                        {
                            archivo.WriteLine(
                                m.Nombre + "," +
                                m.Tipo + "," +
                                m.Edad + "," +
                                m.Propietario + "," +
                                m.Peso);
                        }

                        archivo.Close();

                        Console.WriteLine("Datos guardados.");
                        break;
                }

            } while (opcion != 5);
        }
    }
}