using Kawiarnia.Modele;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace Kawiarnia.Dane
{
    // Wystawianie i odczyt paragonów
    public class Repozytorium_Paragonow : Repozytorium
    {
        private readonly Repozytorium_Zamowien _zamowienia;

        public Repozytorium_Paragonow(string connection_string) : base(connection_string)
        {
            _zamowienia = new Repozytorium_Zamowien(connection_string);
        }

        public Paragon Wystaw(Zamowienie zamowienie, Platnosc platnosc)
        {
            DateTime teraz = DateTime.Now;
            int numer;

            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteTransaction transakcja = polaczenie.BeginTransaction())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.Transaction = transakcja;
                    polecenie.CommandText = @"
                        INSERT INTO Paragony
                            (Zamowienie_Id, Data_Wystawienia, Metoda_Platnosci, Suma, Wplacono, Reszta)
                        VALUES (@Zamowienie_Id, @Data_Wystawienia, @Metoda_Platnosci, @Suma, @Wplacono, @Reszta);
                        SELECT last_insert_rowid();";
                    polecenie.Parameters.AddWithValue("@Zamowienie_Id", zamowienie.Id);
                    polecenie.Parameters.AddWithValue("@Data_Wystawienia",
                        teraz.ToString(Repozytorium_Zamowien.Format_Daty, CultureInfo.InvariantCulture));
                    polecenie.Parameters.AddWithValue("@Metoda_Platnosci", platnosc.Nazwa_Metody);
                    polecenie.Parameters.AddWithValue("@Suma", (double)platnosc.Kwota_Do_Zaplaty);
                    polecenie.Parameters.AddWithValue("@Wplacono", (double)platnosc.Kwota_Wplacona);
                    polecenie.Parameters.AddWithValue("@Reszta", (double)platnosc.Reszta);
                    numer = (int)(long)(polecenie.ExecuteScalar() ?? 0L);
                }

                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.Transaction = transakcja;
                    polecenie.CommandText = "UPDATE Zamowienia SET Czy_Zamkniete = 1 WHERE Id = @Id;";
                    polecenie.Parameters.AddWithValue("@Id", zamowienie.Id);
                    polecenie.ExecuteNonQuery();
                }

                transakcja.Commit();
            }

            return new Paragon(numer, teraz, zamowienie.Numer_Stolika, platnosc.Nazwa_Metody,
                platnosc.Kwota_Do_Zaplaty, platnosc.Kwota_Wplacona, platnosc.Reszta, zamowienie.Pozycje);
        }

        public List<Paragon> Pobierz_Wszystkie()
        {
            List<Paragon> paragony = new List<Paragon>();

            using (SqliteConnection polaczenie = Otworz_Polaczenie())
            using (SqliteCommand zapytanie = polaczenie.CreateCommand())
            {
                zapytanie.CommandText = @"
                    SELECT p.Id, p.Data_Wystawienia, z.Numer_Stolika, p.Metoda_Platnosci,
                           p.Suma, p.Wplacono, p.Reszta, z.Id
                    FROM Paragony p
                    JOIN Zamowienia z ON p.Zamowienie_Id = z.Id
                    ORDER BY p.Id DESC;";

                using (SqliteDataReader czytnik = zapytanie.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        DateTime data = DateTime.ParseExact(czytnik.GetString(1),
                            Repozytorium_Zamowien.Format_Daty, CultureInfo.InvariantCulture);

                        paragony.Add(new Paragon(czytnik.GetInt32(0), data, czytnik.GetInt32(2),
                            czytnik.GetString(3), czytnik.GetDecimal(4), czytnik.GetDecimal(5),
                            czytnik.GetDecimal(6), _zamowienia.Pobierz_Pozycje(czytnik.GetInt32(7))));
                    }
                }
            }

            return paragony;
        }
    }
}
