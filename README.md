# System obsługi kawiarni

Projekt z przedmiotu Programowanie obiektowe. Aplikacja okienkowa (WPF, C#) do przyjmowania
zamówień ze stolików, edycji menu i wystawiania paragonów. Dane są zapisywane w bazie SQLite.

## Uruchomienie

Wymagane: Windows oraz .NET 10 SDK (albo Visual Studio z obsługą .NET 10).

W Visual Studio: otworzyć `Kawiarnia.slnx` i nacisnąć F5.

W terminalu:

```
dotnet run --project Kawiarnia
```

Przy pierwszym uruchomieniu obok pliku programu tworzony jest plik `Kawiarnia.db`
z przykładowym menu i stolikami. Usunięcie tego pliku przywraca dane początkowe.

## Struktura

| Folder | Zawartość |
|---|---|
| `Kawiarnia/Modele` | klasy opisujące menu, stoliki, zamówienia, płatności i paragony |
| `Kawiarnia/Dane` | utworzenie bazy i klasy zapisujące/odczytujące dane |
| `Kawiarnia/Widoki` | zakładki programu i okno paragonu |
