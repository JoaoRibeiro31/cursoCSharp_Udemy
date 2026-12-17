using System;
using System.Collections.Generic;
using System.Text;

namespace CursoCSharp.Fundamentos
{
    class OperadoresRelacionais
    {
        public static void Executar()
        {
            // >, >=, <, <=, ==, !=
            bool ehDeMaior = 18 >= 18;
            Console.WriteLine(ehDeMaior);
            int a = 5;
            int b = 3;
            bool resultado = a != b;
            Console.WriteLine(resultado);
        }
    }
}
