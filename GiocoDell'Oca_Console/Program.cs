using System;

namespace GiocoDell_Oca_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tabellone t = new Tabellone();
            t.Messaggio += Stampa;
            t.Fine += FineGioco;

            Console.WriteLine("GIOCO DELL'OCA - 2 giocatori");

            while (!t.Finito)
            {
                Console.WriteLine();
                Console.WriteLine("Turno del giocatore " + t.GiocatoreCorrente() + " - premi INVIO per lanciare");
                Console.ReadLine();
                t.Lancio();
            }

            Console.WriteLine();
            Console.WriteLine("Premi INVIO per uscire");
            Console.ReadLine();
        }

        static void Stampa(object? sender, string e)
        {
            Console.WriteLine(e);
        }

        static void FineGioco(object? sender, string e)
        {
            Console.WriteLine();
            Console.WriteLine("*** " + e + " ***");
        }
    }
}