using Biblioteka_obiektowo;

Console.WriteLine("Hello, World!");
//klasa 0 moge wszystko pisac co powiem
//drodzy panstwo odrobina slona sluchamy nie gadamy 
//klasa osoba nie mozna utwotworzyc obiektu i teraz klasa osoba bedzie miala prywatne pola imie i naprzyklad zeby byl dobra wystarczy imie 
//klasa osoba dziedziczy klasa biblioteka klasa czytelnik bedziemy mieli do liczenia czytelnikow bedziemy mieli numer ewidencyjny i ten numer ma byc pierwszy numer 
//bedzie mial ksiazki wypożyczone i ksiazki wypozyczone ma byc obojetnie albo lista albo tablica julek idzie do toalety  dobra prosze panstwa
//ksiazki beda lista obiektowa klasy ksiazka robimy se klase ktora bedzie miala tytul autor i czy wypozyczona czyli jezeli ktokolwiek wypozyczy ta ksiazke
//to status tej ksiazki zmieni sie na true i wtedy juz nikt nie moze jej wypożyczyc zrobimy se kolejna  klase biblioteka i
//biblioteka bedzie miala czytelnikow i ksiazki i to mozze byc lista albo tablica w biblitoece mamy wszystkich czytelnikow
//powiem wam zebyscie zaprojektowali sposob wypozyczania ksiazki czyli staramy sie zrobic wypozyczenie ksiazki nastepnie naprzyklad poprosze was o metode 
//bedziecie mieli metode ktora bedzie wyswietlac wszystkie ksiazki w bibliotece i bedzie wyswietlac wszystkie ksiazki wypozyczone i wszystkie ksiazki dostepne
//tak bedzie wygladala kartkowka a nie jakies tam ten tamten owanten 
//autor ma miec nazwisko i wlaczam rzutnik i bierzemy sie do pracy po kazdej klasie comita robisz comita znaczacnegi i archiwizujesz to co zrobiles i wiesz co zrobiles i jak cos sie popsuje to wiesz co zrobiles i mozesz przywrocic do poprzedniego stanu

//Osoba osoba = new Osoba("Janek");
Czytelnik czytelnik = new Czytelnik("Janek");
czytelnik.wypiszInfoOCzytelniku();
Ksiazka ksiazkaLalka = new Ksiazka("Lalka", new Autor("Bolesław "));
Ksiazka ksiazkaDzieci = new Ksiazka("Dzieci z Bullerbyn", new Autor("Astrid "));
Ksiazka ksiazkaEmil = new Ksiazka("Emilia z Smalandii", new Autor("Astrid "));
czytelnik.wypozyczKsiazke(ksiazkaEmil);
czytelnik.wypiszInfoOCzytelniku();
czytelnik.wypozyczKsiazke(ksiazkaEmil) ;
czytelnik.wypozyczKsiazke(ksiazkaDzieci);
czytelnik.wypiszInfoOCzytelniku();
Biblioteka biblioteka = new Biblioteka();
biblioteka.dodajCzytelnikaDoBiblioteki(czytelnik);
biblioteka.dodajKsiazkeDoBiblioteki(ksiazkaDzieci);
biblioteka.dodajKsiazkeDoBiblioteki(ksiazkaEmil);
biblioteka.dodajKsiazkeDoBiblioteki(ksiazkaLalka);
Console.WriteLine("testowanie metody w bibliotece");
biblioteka.wypiszKsiazkiDostepne();
czytelnik.oddajWszystkieKsiazkiDoBiblioteki();
Console.WriteLine("testowanie metody w bibliotece po oddaniu ksiazek");
biblioteka.wypiszKsiazkiDostepne();