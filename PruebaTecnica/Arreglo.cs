using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica
{
    public class Arreglo
    {
        public static (int segundoMayor, int segundoMenor) EncontrarSegundoMayorYMenor(int[] array)
        {
            

            var ordenados = array.Distinct().OrderBy(n => n).ToList();

           
            int segundoMenor = ordenados[1];
            int segundoMayor = ordenados[ordenados.Count - 2]; 

            return (segundoMayor, segundoMenor);
        }     

    }
}
