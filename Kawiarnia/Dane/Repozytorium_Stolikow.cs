using Kawiarnia.Modele;
using Microsoft.Data.Sqlite;

namespace Kawiarnia.Dane
{
    // Odczyt i zapis stolików
    public class Repozytorium_Stolikow : Repozytorium
    {
        public Repozytorium_Stolikow(string connection_string) : base(connection_string)
        {
        }

        public List<Stolik> Pobierz_Wszystkie()
        {
            List<Stolik> stoliki = new List<Stolik>();

            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand zapytanie = polaczenie.CreateCommand())
            {
                zapytanie.CommandText = @"
                    SELECT s.Id, s.Numer, s.Liczba_Miejsc,
                           EXISTS (SELECT 1 FROM Zamowienia z
                                   WHERE z.Stolik_Id = s.Id AND z.Czy_Zamkniete = 0)
                    FROM Stoliki s
                    ORDER BY s.Numer;";

                using (SqliteDataReader czytnik = zapytanie.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        Stolik stolik = new Stolik(czytnik.GetInt32(1), czytnik.GetInt32(2), czytnik.GetInt32(0));
                        stolik.Czy_Zajety = czytnik.GetBoolean(3);
                        stoliki.Add(stolik);
                    }
                }
            }

            return stoliki;
        }

        public void Dodaj(Stolik stolik)
        {
            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand polecenie = polaczenie.CreateCommand())
            {
                polecenie.CommandText = @"
                    INSERT INTO Stoliki (Numer, Liczba_Miejsc) VALUES (@Numer, @Liczba_Miejsc);
                    SELECT last_insert_rowid();";
                polecenie.Parameters.AddWithValue("@Numer", stolik.Numer);
                polecenie.Parameters.AddWithValue("@Liczba_Miejsc", stolik.Liczba_Miejsc);
                stolik.Id = (int)(long)(polecenie.ExecuteScalar() ?? 0L);
            }
        }

        public void Zaktualizuj(Stolik stolik)
        {
            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand polecenie = polaczenie.CreateCommand())
            {
                polecenie.CommandText = @"
                    UPDATE Stoliki SET Numer = @Numer, Liczba_Miejsc = @Liczba_Miejsc WHERE Id = @Id;
                    UPDATE Zamowienia SET Numer_Stolika = @Numer WHERE Stolik_Id = @Id AND Czy_Zamkniete = 0;";
                polecenie.Parameters.AddWithValue("@Id", stolik.Id);
                polecenie.Parameters.AddWithValue("@Numer", stolik.Numer);
                polecenie.Parameters.AddWithValue("@Liczba_Miejsc", stolik.Liczba_Miejsc);
                polecenie.ExecuteNonQuery();
            }
        }

        public void Usun(int id)
        {
            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand polecenie = polaczenie.CreateCommand())
            {
                polecenie.CommandText = "DELETE FROM Stoliki WHERE Id = @Id;";
                polecenie.Parameters.AddWithValue("@Id", id);
                polecenie.ExecuteNonQuery();
            }
        }
    }
}
