using Kawiarnia.Modele;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace Kawiarnia.Dane
{
    // Odczyt i zapis zamówień
    public class Repozytorium_Zamowien : Repozytorium
    {
        public const string Format_Daty = "yyyy-MM-dd HH:mm:ss";

        public Repozytorium_Zamowien(string connection_string) : base(connection_string)
        {
        }

        public Zamowienie? Pobierz_Otwarte(Stolik stolik)
        {
            Zamowienie? zamowienie = null;

            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand zapytanie = polaczenie.CreateCommand())
            {
                zapytanie.CommandText = @"
                    SELECT Id, Data_Otwarcia FROM Zamowienia
                    WHERE Stolik_Id = @Stolik_Id AND Czy_Zamkniete = 0;";
                zapytanie.Parameters.AddWithValue("@Stolik_Id", stolik.Id);

                using (SqliteDataReader czytnik = zapytanie.ExecuteReader())
                {
                    if (czytnik.Read())
                    {
                        DateTime data = DateTime.ParseExact(czytnik.GetString(1), Format_Daty,
                            CultureInfo.InvariantCulture);
                        zamowienie = new Zamowienie(stolik.Id, stolik.Numer, data, czytnik.GetInt32(0));
                    }
                }
            }

            if (zamowienie != null)
            {
                foreach (Pozycja_Zamowienia pozycja in Pobierz_Pozycje(zamowienie.Id))
                {
                    zamowienie.Dodaj_Wczytana_Pozycje(pozycja);
                }
            }

            return zamowienie;
        }

        public List<Pozycja_Zamowienia> Pobierz_Pozycje(int id_zamowienia)
        {
            List<Pozycja_Zamowienia> pozycje = new List<Pozycja_Zamowienia>();

            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand zapytanie = polaczenie.CreateCommand())
            {
                zapytanie.CommandText = @"
                    SELECT Pozycja_Menu_Id, Nazwa, Cena_Jednostkowa, Ilosc FROM Pozycje_Zamowien
                    WHERE Zamowienie_Id = @Zamowienie_Id
                    ORDER BY Id;";
                zapytanie.Parameters.AddWithValue("@Zamowienie_Id", id_zamowienia);

                using (SqliteDataReader czytnik = zapytanie.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        int? id_pozycji_menu = czytnik.IsDBNull(0) ? null : czytnik.GetInt32(0);
                        pozycje.Add(new Pozycja_Zamowienia(id_pozycji_menu, czytnik.GetString(1),
                            czytnik.GetDecimal(2), czytnik.GetInt32(3)));
                    }
                }
            }

            return pozycje;
        }

        public void Zapisz(Zamowienie zamowienie)
        {
            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteTransaction transakcja = polaczenie.BeginTransaction())
            {
                int id_zamowienia = zamowienie.Id;

                if (id_zamowienia == 0)
                {
                    using (SqliteCommand polecenie = polaczenie.CreateCommand())
                    {
                        polecenie.Transaction = transakcja;
                        polecenie.CommandText = @"
                            INSERT INTO Zamowienia (Stolik_Id, Numer_Stolika, Data_Otwarcia)
                            VALUES (@Stolik_Id, @Numer_Stolika, @Data_Otwarcia);
                            SELECT last_insert_rowid();";
                        polecenie.Parameters.AddWithValue("@Stolik_Id", zamowienie.Id_Stolika);
                        polecenie.Parameters.AddWithValue("@Numer_Stolika", zamowienie.Numer_Stolika);
                        polecenie.Parameters.AddWithValue("@Data_Otwarcia",
                            zamowienie.Data_Otwarcia.ToString(Format_Daty, CultureInfo.InvariantCulture));
                        id_zamowienia = (int)(long)(polecenie.ExecuteScalar() ?? 0L);
                    }
                }

                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.Transaction = transakcja;
                    polecenie.CommandText = "DELETE FROM Pozycje_Zamowien WHERE Zamowienie_Id = @Zamowienie_Id;";
                    polecenie.Parameters.AddWithValue("@Zamowienie_Id", id_zamowienia);
                    polecenie.ExecuteNonQuery();
                }

                foreach (Pozycja_Zamowienia pozycja in zamowienie.Pozycje)
                {
                    using (SqliteCommand polecenie = polaczenie.CreateCommand())
                    {
                        polecenie.Transaction = transakcja;
                        polecenie.CommandText = @"
                            INSERT INTO Pozycje_Zamowien
                                (Zamowienie_Id, Pozycja_Menu_Id, Nazwa, Cena_Jednostkowa, Ilosc)
                            VALUES (@Zamowienie_Id, @Pozycja_Menu_Id, @Nazwa, @Cena_Jednostkowa, @Ilosc);";
                        polecenie.Parameters.AddWithValue("@Zamowienie_Id", id_zamowienia);
                        polecenie.Parameters.AddWithValue("@Pozycja_Menu_Id",
                            (object?)pozycja.Id_Pozycji_Menu ?? DBNull.Value);
                        polecenie.Parameters.AddWithValue("@Nazwa", pozycja.Nazwa);
                        polecenie.Parameters.AddWithValue("@Cena_Jednostkowa", (double)pozycja.Cena_Jednostkowa);
                        polecenie.Parameters.AddWithValue("@Ilosc", pozycja.Ilosc);
                        polecenie.ExecuteNonQuery();
                    }
                }

                transakcja.Commit();

                zamowienie.Id = id_zamowienia;
            }
        }

        public void Usun(int id)
        {
            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand polecenie = polaczenie.CreateCommand())
            {
                polecenie.CommandText = "DELETE FROM Zamowienia WHERE Id = @Id;";
                polecenie.Parameters.AddWithValue("@Id", id);
                polecenie.ExecuteNonQuery();
            }
        }
    }
}
