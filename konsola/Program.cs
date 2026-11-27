using System;
using Wynagrodzenia;

class Program
{
    static void Main(string[] args)
    {
        KalkulatorWynagrodzen k1 = new KalkulatorWynagrodzen(5000m, RodzajUmowy.UmowaOPrace, false);
        KalkulatorWynagrodzen k2 = new KalkulatorWynagrodzen(4500m, RodzajUmowy.UmowaZlecenie, true);

        Wypisz("Wariant 1: umowa o prace, bez ulgi", k1);
        Wypisz("Wariant 2: umowa zlecenie, z ulga dla mlodych", k2);

        Console.WriteLine("Nacisnij Enter...");
        Console.ReadLine();
    }

    static void Wypisz(string opis, KalkulatorWynagrodzen k)
    {
        Console.WriteLine("=== " + opis + " ===");
        Console.WriteLine("Brutto:       " + k.KwotaBrutto + " PLN");
        Console.WriteLine("ZUS:          " + k.ObliczSkladkiZus() + " PLN");
        Console.WriteLine("Zdrowotna:    " + k.ObliczSkladkeZdrowotna() + " PLN");
        Console.WriteLine("Zaliczka PIT: " + k.ObliczZaliczkePit() + " PLN");
        Console.WriteLine("NETTO:        " + k.ObliczNetto() + " PLN");
        Console.WriteLine();
    }
}