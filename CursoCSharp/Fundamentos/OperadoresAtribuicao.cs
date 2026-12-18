using System;
using System.Collections.Generic;
using System.Text;

namespace CursoCSharp.Fundamentos
{
    class OperadoresAtribuicao
    {
        public static void Executar()
        {
            var num1 = 3;
            num1 += 10;
            Console.WriteLine(num1);

            var num2 = 3;
            num2 -= 10;
            Console.WriteLine(num2);
            
            var num3 = 3;
            num3 *= 10;
            Console.WriteLine(num3);
            
            var num4 = 10;
            num4 /= 2;
            Console.WriteLine(num4);
            
            var num5 = 10;
            num5 %= 3;
            Console.WriteLine(num5);
        }
    }
}
