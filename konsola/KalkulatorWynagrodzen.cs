using System;

namespace Wynagrodzenia
{
    public enum RodzajUmowy
    {
        UmowaOPrace,
        UmowaZlecenie
    }

    /*****************************************************
    * nazwa klasy: KalkulatorWynagrodzen
    * opis klasy: Liczy skladki ZUS, skladke zdrowotna,
    *             zaliczke na PIT i wynagrodzenie netto
    * pola: kwotaBrutto, rodzajUmowy, ulgaDlaMlodych
    * autor: 12345678901
    *****************************************************/
    public class KalkulatorWynagrodzen
    {
        private decimal kwotaBrutto;
        private RodzajUmowy rodzajUmowy;
        private bool ulgaDlaMlodych;

        public KalkulatorWynagrodzen(decimal kwota, RodzajUmowy umowa, bool ulga)
        {
            kwotaBrutto = kwota;
            rodzajUmowy = umowa;
            ulgaDlaMlodych = ulga;
        }

        public decimal KwotaBrutto
        {
            get { return kwotaBrutto; }
        }

        public RodzajUmowy Umowa
        {
            get { return rodzajUmowy; }
        }

        public bool UlgaDlaMlodych
        {
            get { return ulgaDlaMlodych; }
        }

        public decimal ObliczSkladkiZus()
        {
            return Math.Round(kwotaBrutto * 0.1371m, 2, MidpointRounding.AwayFromZero);
        }

        public decimal ObliczSkladkeZdrowotna()
        {
            decimal podstawa = kwotaBrutto - ObliczSkladkiZus();
            return Math.Round(podstawa * 0.09m, 2, MidpointRounding.AwayFromZero);
        }

        public decimal ObliczZaliczkePit()
        {
            if (ulgaDlaMlodych == true)
            {
                return 0.00m;
            }

            decimal podstawa = kwotaBrutto - ObliczSkladkiZus();
            return Math.Round(podstawa * 0.12m, 2, MidpointRounding.AwayFromZero);
        }

        public decimal ObliczNetto()
        {
            return kwotaBrutto
                 - ObliczSkladkiZus()
                 - ObliczSkladkeZdrowotna()
                 - ObliczZaliczkePit();
        }

        public static bool CzyKwotaPoprawna(decimal kwota)
        {
            if (kwota > 0)
            {
                return true;
            }
            return false;
        }
    }
}