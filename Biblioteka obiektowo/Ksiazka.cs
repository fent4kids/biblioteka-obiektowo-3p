using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteka_obiektowo
{
    public class Ksiazka
    {
        public string Tytul { get; set; }
        public Autor autor { get; set; }
        public bool czyWypozyczona { get; set; }
        
        public Ksiazka(string tytul, Autor autor)
        {
            Tytul = tytul;
            this.autor = autor;
            czyWypozyczona = false;
        }
        public override string ToString()
        {
            return "Tytuł:" + Tytul;
        }

    }
}
