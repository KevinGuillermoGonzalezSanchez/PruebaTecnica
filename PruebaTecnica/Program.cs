using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica
{
    public class Program
    {
        public static void Main(string[] args)
        {

            {


                Console.WriteLine("Ingrese una cadena de texto:");
                string palabra = Console.ReadLine();


                if (EsPalindromo(palabra))
                {
                    Console.WriteLine("La cadena ingresada es palíndroma.");
                }
                else
                {
                    Console.WriteLine("La cadena ingresada NO es palíndroma.");
                }






                Animal loro = new Animal("Loro Verde", 2, "Macho", "Verde", false, "Amazonas", "Nueces");

                Animal jaguar = new Animal("Jaguar Negro", 5, "Hembra", "Negro", true, "Selva", "Carne");

                // Acciones
                loro.Comer();
                jaguar.Cazar(loro);
                loro.Esconderse();



                int[] numeros = { 5, 2, 8, 2, 9, 1, 9 };
                var resultado =Arreglo.EncontrarSegundoMayorYMenor(numeros);
                Console.WriteLine($"Segundo mayor: {resultado.segundoMayor}, Segundo menor: {resultado.segundoMenor}");



                Console.ReadKey();
            }
        }


        public static bool EsPalindromo(string palabra)
        {

            palabra = palabra.Replace(" ", "").ToLower();


            char[] arregloTexto = palabra.ToCharArray();
            Array.Reverse(arregloTexto);
            string textoReverso = new string(arregloTexto);

            return palabra == textoReverso;
        }





    }
}
