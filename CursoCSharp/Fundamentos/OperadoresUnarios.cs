using System;
using System.Collections.Generic;
using System.Text;

namespace CursoCSharp.Fundamentos
{
    class OperadoresUnarios
    {
        public static void Executar()
        {
            var valorNegativo = -5;
            var valorPositivo = +5;
            Console.WriteLine(valorNegativo);
            Console.WriteLine(valorPositivo);
            var numero = 5;
            Console.WriteLine(-numero);
            Console.WriteLine(+numero);
            numero++;
            Console.WriteLine(numero);
            numero--;
            Console.WriteLine(numero);
            bool verdadeiro = true;
            Console.WriteLine(verdadeiro);
            Console.WriteLine(!verdadeiro);
        }
    }
}
