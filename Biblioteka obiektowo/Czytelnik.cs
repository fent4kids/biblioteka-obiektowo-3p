using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteka_obiektowo
{
    internal class Czytelnik:Osoba
    {
        private static int   licznikCzytelnikow;
        private int nrEwidencyjny;
        private List<Ksiazka> ksiazkiWypozyczone;

        public Czytelnik(string imie) : base(imie)
        {
            licznikCzytelnikow++;
            nrEwidencyjny = licznikCzytelnikow;
            ksiazkiWypozyczone = new List<Ksiazka>();
        }
        public void wypozyczKsiazke(Ksiazka ksiazka)
        
        {
            if (ksiazka.czyWypozyczona == true)
            {
               Console.WriteLine("Ksiazka jest juz wypozyczona");   
            }
            else
            {
             ksiazkiWypozyczone.Add(ksiazka);
                ksiazka.czyWypozyczona = true;
            }
        }
        public void wypiszInfoOCzytelniku()
        {
            Console.WriteLine("imie :" + imie);
            Console.WriteLine("nr w bibliotece :" + nrEwidencyjny);
            Console.WriteLine("Wypozyczone ksiażki :");
            foreach (Ksiazka ksiazka in ksiazkiWypozyczone)
            {
                Console.WriteLine(ksiazka.ToString());
            }
        }

    }
}
