using Kawiarnia.Modele;
using Microsoft.Data.Sqlite;

namespace Kawiarnia.Dane
{
    // Odczyt i zapis pozycji menu
    public class Repozytorium_Menu : Repozytorium
    {
        public Repozytorium_Menu(string connection_string) : base(connection_string)
        {
        }

        public List<Pozycja_Menu> Pobierz_Wszystkie()
        {
            List<Pozycja_Menu> pozycje = new List<Pozycja_Menu>();

            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand zapytanie = polaczenie.CreateCommand())
            {
                zapytanie.CommandText = @"
                    SELECT Id, Typ, Nazwa, Cena, Czy_Dostepna,
                           Pojemnosc_Ml, Czy_Z_Mlekiem, Waga_G, Czy_Wegetarianska
                    FROM Pozycje_Menu
                    ORDER BY Typ, Nazwa;";

                using (SqliteDataReader czytnik = zapytanie.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        pozycje.Add(Utworz_Pozycje(czytnik));
                    }
                }
            }

            return pozycje;
        }

        public void Dodaj(Pozycja_Menu pozycja)
        {
            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand polecenie = polaczenie.CreateCommand())
            {
                polecenie.CommandText = @"
                    INSERT INTO Pozycje_Menu (Typ, Nazwa, Cena, Czy_Dostepna,
                        Pojemnosc_Ml, Czy_Z_Mlekiem, Waga_G, Czy_Wegetarianska)
                    VALUES (@Typ, @Nazwa, @Cena, @Czy_Dostepna,
                        @Pojemnosc_Ml, @Czy_Z_Mlekiem, @Waga_G, @Czy_Wegetarianska);
                    SELECT last_insert_rowid();";

                Dodaj_Parametry(polecenie, pozycja);
                pozycja.Id = (int)(long)(polecenie.ExecuteScalar() ?? 0L);
            }
        }

        public void Zaktualizuj(Pozycja_Menu pozycja)
        {
            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand polecenie = polaczenie.CreateCommand())
            {
                polecenie.CommandText = @"
                    UPDATE Pozycje_Menu
                    SET Typ = @Typ, Nazwa = @Nazwa, Cena = @Cena, Czy_Dostepna = @Czy_Dostepna,
                        Pojemnosc_Ml = @Pojemnosc_Ml, Czy_Z_Mlekiem = @Czy_Z_Mlekiem,
                        Waga_G = @Waga_G, Czy_Wegetarianska = @Czy_Wegetarianska
                    WHERE Id = @Id;";

                Dodaj_Parametry(polecenie, pozycja);
                polecenie.Parameters.AddWithValue("@Id", pozycja.Id);
                polecenie.ExecuteNonQuery();
            }
        }

        public void Usun(int id)
        {
            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand polecenie = polaczenie.CreateCommand())
            {
                polecenie.CommandText = "DELETE FROM Pozycje_Menu WHERE Id = @Id;";
                polecenie.Parameters.AddWithValue("@Id", id);
                polecenie.ExecuteNonQuery();
            }
        }

        private static Pozycja_Menu Utworz_Pozycje(SqliteDataReader czytnik)
        {
            int id = czytnik.GetInt32(0);
            string typ = czytnik.GetString(1);
            string nazwa = czytnik.GetString(2);
            decimal cena = czytnik.GetDecimal(3);
            bool czy_dostepna = czytnik.GetBoolean(4);

            switch (typ)
            {
                case "Kawa":
                    return new Kawa(nazwa, cena, czytnik.GetInt32(5), czytnik.GetBoolean(6), czy_dostepna, id);
                case "Napój":
                    return new Napoj(nazwa, cena, czytnik.GetInt32(5), czy_dostepna, id);
                case "Deser":
                    return new Deser(nazwa, cena, czytnik.GetInt32(7), czy_dostepna, id);
                case "Przekąska":
                    return new Przekaska(nazwa, cena, czytnik.GetBoolean(8), czy_dostepna, id);
                default:
                    throw new InvalidOperationException($"Nieznany typ pozycji menu: {typ}");
            }
        }

        private static void Dodaj_Parametry(SqliteCommand polecenie, Pozycja_Menu pozycja)
        {
            object pojemnosc = DBNull.Value;
            object mleko = DBNull.Value;
            object waga = DBNull.Value;
            object wegetarianska = DBNull.Value;

            if (pozycja is Napoj napoj)
            {
                pojemnosc = napoj.Pojemnosc_Ml;
            }

            if (pozycja is Kawa kawa)
            {
                mleko = kawa.Czy_Z_Mlekiem;
            }

            if (pozycja is Deser deser)
            {
                waga = deser.Waga_G;
            }

            if (pozycja is Przekaska przekaska)
            {
                wegetarianska = przekaska.Czy_Wegetarianska;
            }

            polecenie.Parameters.AddWithValue("@Typ", pozycja.Typ_Pozycji);
            polecenie.Parameters.AddWithValue("@Nazwa", pozycja.Nazwa);
            polecenie.Parameters.AddWithValue("@Cena", (double)pozycja.Cena);
            polecenie.Parameters.AddWithValue("@Czy_Dostepna", pozycja.Czy_Dostepna);
            polecenie.Parameters.AddWithValue("@Pojemnosc_Ml", pojemnosc);
            polecenie.Parameters.AddWithValue("@Czy_Z_Mlekiem", mleko);
            polecenie.Parameters.AddWithValue("@Waga_G", waga);
            polecenie.Parameters.AddWithValue("@Czy_Wegetarianska", wegetarianska);
        }
    }
}
