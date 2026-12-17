using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CursoCSharp.Fundamentos
{
    internal class NotacaoPonto
    {
        public static void Executar()
        {
            var saudacao = "olá".ToUpper().Insert/*coloca a seguinte frase na posição
                                                  * especificada que é 3, lembrando que a posição 
                                                  * sempre começa em 0*/(3, " Word!")
                .Replace/*Troca uma substring por outra*/("Word!", "Mundo");

            Console.WriteLine(saudacao);

            Console.WriteLine("Teste".Length); // Length mostra a quantidade de caracteres

            // Está falando que essa variável não aponta para lugar nenhum, é nula, não tem valor
            string valorImportante = null; 
            Console.WriteLine(valorImportante?.Length); // O ? faz com que o Length só seja chamado se a variável não for nula
        }
    }
}
