using Microsoft.Data.Sqlite;

namespace Kawiarnia.Dane
{
    // Klasa bazowa dla klas korzystających z bazy
    public abstract class Repozytorium
    {
        private readonly string _connection_string;

        protected Repozytorium(string connection_string)
        {
            _connection_string = connection_string;
        }

        protected SqliteConnection Otworz_Polaczenie()
        {
            SqliteConnection polaczenie = new SqliteConnection(_connection_string);
            polaczenie.Open();
            return polaczenie;
        }
    }
}
