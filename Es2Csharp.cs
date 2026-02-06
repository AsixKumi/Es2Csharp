/******************************************************************************

Welcome to GDB Online.
GDB online is an online compiler and debugger tool for C, C++, Python, Java, PHP, Ruby, Perl,
C#, OCaml, VB, Swift, Pascal, Fortran, Haskell, Objective-C, Assembly, HTML, CSS, JS, SQLite, Prolog.
Code, Compile, Run and Debug online from anywhere in world.

*******************************************************************************/
using System;

class Program
{
    static void Main()
    {
        Console.Write("Inserisci un numero: ");
        string numero = Console.ReadLine();

        bool sicura = true;
        int direzione = 0; // 1 = crescente, -1 = decrescente

        for (int i = 1; i < numero.Length; i++)
        {
            int a = numero[i - 1] - '0';
            int b = numero[i] - '0';

            int nuovaDirezione = 0;

            if (b > a) nuovaDirezione = 1;
            else if (b < a) nuovaDirezione = -1;
            else
            {
                sicura = false;
                break;
            }

            if (direzione != 0 && nuovaDirezione == direzione)
            {
                sicura = false;
                break;
            }

            direzione = nuovaDirezione;
        }

        if (sicura)
            Console.WriteLine("Strada sicura");
        else
            Console.WriteLine("Strada NON sicura");
    }
}
