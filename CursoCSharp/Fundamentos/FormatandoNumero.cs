using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CursoCSharp.Fundamentos
{
    class FormatandoNumero
    {
        public static void Executar()
        {
            double valor = 15.175;
            Console.WriteLine(valor.ToString("F1")); // 15,2
            Console.WriteLine(valor.ToString("C")); // R$ 15,17
            Console.WriteLine(valor.ToString("P")); // 1.517,50 %
            Console.WriteLine(valor.ToString("#.##")); // 15,18

            CultureInfo cultura = new CultureInfo("pt-BR");
            Console.WriteLine(valor.ToString("C0", cultura)); // R$ 15

            int inteiro = 256;
            Console.WriteLine(inteiro.ToString("D10")); // 0000000256
        }
    }
}
