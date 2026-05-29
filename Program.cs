using System;
using System.Collections.Generic;

class Animal
{
    public string Nombre { get; }
    public string Raza { get; }

    public Animal(string nombre, string raza)
    {
        Nombre = nombre;
        Raza = raza;
    }

    public virtual string Sonido()
    {
        return "";
    }
}

class Perro : Animal
{
    public Perro(string nombre, string raza) : base(nombre, raza) { }

    public override string Sonido()
    {
        return "Guau";
    }
}

class Gato : Animal
{
    public Gato(string nombre, string raza) : base(nombre, raza) { }

    public override string Sonido()
    {
        return "Miau";
    }
}

class Persona
{
    public string Nombre { get; }
    public string DNI { get; }

    public List<Animal> Mascotas = new List<Animal>();

    public Persona(string nombre, string dni)
    {
        Nombre = nombre;
        DNI = dni;
    }

    public void AdoptarMascota(Animal animal)
    {
        Mascotas.Add(animal);
    }
}

class Refugio
{
    public List<Animal> Animales = new List<Animal>();
    public List<Persona> Personas = new List<Persona>();
}

class Program
{
    static void Main()
    {
        Refugio refugio = new Refugio();

        refugio.Animales.Add(new Perro("Rex", "Labrador"));
        refugio.Animales.Add(new Gato("Luna", "Siames"));
        refugio.Animales.Add(new Perro("Max", "Caniche"));

        refugio.Personas.Add(new Persona("Juan", "123"));
        refugio.Personas.Add(new Persona("Maria", "456"));

        int opcion = 0;

        while (opcion != 5)
        {
            Console.WriteLine("\n1 Mostrar animales");
            Console.WriteLine("2 Registrar persona");
            Console.WriteLine("3 Adoptar");
            Console.WriteLine("4 Mostrar adoptantes");
            Console.WriteLine("5 Salir");

            int.TryParse(Console.ReadLine(), out opcion);

            if (opcion == 1)
            {
                for (int i = 0; i < refugio.Animales.Count; i++)
                {
                    Animal a = refugio.Animales[i];

                    Console.WriteLine(
                        i + " - " +
                        a.GetType().Name + " " +
                        a.Nombre + " " +
                        a.Raza + " " +
                        a.Sonido()
                    );
                }
            }

            else if (opcion == 2)
            {
                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("DNI: ");
                string dni = Console.ReadLine();

                refugio.Personas.Add(new Persona(nombre, dni));
            }

            else if (opcion == 3)
            {
                Console.Write("DNI: ");
                string dni = Console.ReadLine();

                Persona persona = null;

                foreach (Persona p in refugio.Personas)
                {
                    if (p.DNI == dni)
                    {
                        persona = p;
                    }
                }

                if (persona == null)
                {
                    Console.WriteLine("Persona no encontrada");
                }
                else
                {
                    for (int i = 0; i < refugio.Animales.Count; i++)
                    {
                        Console.WriteLine(i + " - " + refugio.Animales[i].Nombre);
                    }

                    int num;
                    int.TryParse(Console.ReadLine(), out num);

                    if (num >= 0 && num < refugio.Animales.Count)
                    {
                        persona.AdoptarMascota(refugio.Animales[num]);

                        Console.WriteLine(
                            persona.Nombre + " adopto a " +
                            refugio.Animales[num].Nombre
                        );

                        refugio.Animales.RemoveAt(num);
                    }
                    else
                    {
                        Console.WriteLine("Animal inexistente");
                    }
                }
            }

            else if (opcion == 4)
            {
                foreach (Persona p in refugio.Personas)
                {
                    Console.WriteLine("\n" + p.Nombre);

                    if (p.Mascotas.Count == 0)
                    {
                        Console.WriteLine("No adopto mascotas");
                    }
                    else
                    {
                        foreach (Animal a in p.Mascotas)
                        {
                            Console.WriteLine(
                                a.GetType().Name + " " +
                                a.Nombre + " " +
                                a.Raza
                            );
                        }
                    }
                }
            }
        }
    }
}


