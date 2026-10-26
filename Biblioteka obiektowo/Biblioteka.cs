using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteka_obiektowo
{
   public class Biblioteka
    {
        public List<Ksiazka> KsiazkaList { get; set; }  
        public List<Czytelnik> CzytelnikList { get; set; }
        public Biblioteka()
        {
            KsiazkaList = new List<Ksiazka>();
            CzytelnikList = new List<Czytelnik>();
        }
        public void dodajKsiazkeDoBiblioteki(Ksiazka ksiazka)
        {
            KsiazkaList.Add(ksiazka);
        }
        public void dodajCzytelnikaDoBiblioteki(Czytelnik czytelnik)
        {
            if (CzytelnikList.Contains(czytelnik))
            {
                Console.WriteLine("Czytelnik jest juz w bibliotece");
            }
            else
            {
                CzytelnikList.Add(czytelnik);
            }
        }
        public void wypiszKsiazkiDostepne()
        {
            Console.WriteLine("Ksiazki dostepne w bibliotece :");
            foreach (Ksiazka ksiazka in KsiazkaList)
            {
                if(ksiazka.czyWypozyczona == false)
                {
                    Console.WriteLine(ksiazka);
                }
            }
        }

    }
}
