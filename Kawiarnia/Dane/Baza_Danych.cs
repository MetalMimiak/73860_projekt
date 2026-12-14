using Kawiarnia.Modele;
using Microsoft.Data.Sqlite;
using System.IO;

namespace Kawiarnia.Dane
{
    // Tworzy tabele i przykładowe dane przy pierwszym uruchomieniu
    public static class Baza_Danych
    {
        public static readonly string Connection_String =
            $"Data Source={Path.Combine(AppContext.BaseDirectory, "Kawiarnia.db")}";

        public static void Utworz_Baze()
        {
            bool czy_nowa_baza;

            using (SqliteConnection polaczenie = new SqliteConnection(Connection_String))
            {
                polaczenie.Open();

                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table';";
                    czy_nowa_baza = (long)(polecenie.ExecuteScalar() ?? 0L) == 0;
                }

                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Pozycje_Menu (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Typ TEXT NOT NULL,
                            Nazwa TEXT NOT NULL,
                            Cena REAL NOT NULL,
                            Czy_Dostepna INTEGER NOT NULL,
                            Pojemnosc_Ml INTEGER,
                            Czy_Z_Mlekiem INTEGER,
                            Waga_G INTEGER,
                            Czy_Wegetarianska INTEGER
                        );

                        CREATE TABLE IF NOT EXISTS Stoliki (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Numer INTEGER NOT NULL UNIQUE,
                            Liczba_Miejsc INTEGER NOT NULL
                        );

                        CREATE TABLE IF NOT EXISTS Zamowienia (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Stolik_Id INTEGER,
                            Numer_Stolika INTEGER NOT NULL,
                            Data_Otwarcia TEXT NOT NULL,
                            Czy_Zamkniete INTEGER NOT NULL DEFAULT 0,
                            FOREIGN KEY (Stolik_Id) REFERENCES Stoliki(Id) ON DELETE SET NULL
                        );

                        CREATE TABLE IF NOT EXISTS Pozycje_Zamowien (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Zamowienie_Id INTEGER NOT NULL,
                            Pozycja_Menu_Id INTEGER,
                            Nazwa TEXT NOT NULL,
                            Cena_Jednostkowa REAL NOT NULL,
                            Ilosc INTEGER NOT NULL,
                            FOREIGN KEY (Zamowienie_Id) REFERENCES Zamowienia(Id) ON DELETE CASCADE,
                            FOREIGN KEY (Pozycja_Menu_Id) REFERENCES Pozycje_Menu(Id) ON DELETE SET NULL
                        );

                        CREATE TABLE IF NOT EXISTS Paragony (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Zamowienie_Id INTEGER NOT NULL UNIQUE,
                            Data_Wystawienia TEXT NOT NULL,
                            Metoda_Platnosci TEXT NOT NULL,
                            Suma REAL NOT NULL,
                            Wplacono REAL NOT NULL,
                            Reszta REAL NOT NULL,
                            FOREIGN KEY (Zamowienie_Id) REFERENCES Zamowienia(Id)
                        );";
                    polecenie.ExecuteNonQuery();
                }
            }

            if (czy_nowa_baza)
            {
                Dodaj_Przykladowe_Dane();
            }
        }

        private static void Dodaj_Przykladowe_Dane()
        {
            Repozytorium_Menu menu = new Repozytorium_Menu(Connection_String);
            Repozytorium_Stolikow stoliki = new Repozytorium_Stolikow(Connection_String);

            List<Pozycja_Menu> pozycje = new List<Pozycja_Menu>
            {
                new Kawa("Espresso", 8.00M, 40, false),
                new Kawa("Cappuccino", 14.00M, 250, true),
                new Kawa("Caffe latte", 15.00M, 350, true),
                new Napoj("Herbata czarna", 10.00M, 400),
                new Napoj("Lemoniada", 13.00M, 300),
                new Deser("Sernik", 17.00M, 150),
                new Deser("Szarlotka", 16.00M, 180),
                new Przekaska("Kanapka z serem", 14.50M, true),
                new Przekaska("Tost z szynką", 16.50M, false)
            };

            foreach (Pozycja_Menu pozycja in pozycje)
            {
                menu.Dodaj(pozycja);
            }

            stoliki.Dodaj(new Stolik(1, 2));
            stoliki.Dodaj(new Stolik(2, 2));
            stoliki.Dodaj(new Stolik(3, 4));
            stoliki.Dodaj(new Stolik(4, 4));
            stoliki.Dodaj(new Stolik(5, 6));
        }
    }
}
