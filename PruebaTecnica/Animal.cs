using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica
{
    public class Animal
    {
        public string Sexo { get; set; }
        public string Color { get; set; }
        public bool Mamifero { get; set; }
        public string Habitat { get; set; }
        public string Alimento { get; set; }
        public string Nombre { get; set; }
        public int Edad {  get; set; }

        public Animal() { }

        public Animal(string nombre, int edad, string sexo, string color, bool mamifero, string habitat, string alimento)
        {
            Nombre = nombre;
            Edad = edad;
            Sexo = sexo;
            Color = color;
            Mamifero = mamifero;
            Habitat = habitat;
            Alimento = alimento;
        }

        // Métodos
        public void Comer()
        {
            Console.WriteLine($"{Nombre} está comiendo {Alimento}.");
        }

        public void Cazar(Animal presa)
        {
            Console.WriteLine($"{Nombre} está cazando a {presa.Nombre}.");
        }

        public void Dormir()
        {
            Console.WriteLine($"{Nombre} está durmiendo.");
        }

        public void Esconderse()
        {
            Console.WriteLine($"{Nombre} se está escondiendo.");
        }
    }
}
