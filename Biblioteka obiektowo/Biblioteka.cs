using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteka_obiektowo
{
   public class Biblioteka
    {
        public List<Ksiazka> KsiazkaList { get; set; }  
        public List<Czytelnik>CzytelnikList { get; set; }
        public Biblioteka()
        {
            KsiazkaList = new List<Ksiazka>();
            CzytelnikList = new List<Czytelnik>();
        }
        public void dodajKsiazkeDoBiblioteki(Ksiazka ksiazka)
        {
            KsiazkaList.Add(ksiazka);
        }
    }
}
