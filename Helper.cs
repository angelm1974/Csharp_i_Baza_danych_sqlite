using System;
using System.Linq;
using System.Text.Json;
using BazaDanych.Data;
using BazaDanych.Models;

namespace BazaDanych
{
    public static class Helper
    {
        private static readonly AppDbContext _db = new();

        static Helper()
        {
            _db.Database.EnsureCreated();
        }

        public static void RunMenu()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            while (true)
            {
                WyswietlMenu();
                var key = Console.ReadKey(true);
                switch (char.ToLowerInvariant(key.KeyChar))
                {
                    case 'd': DodajOsobe(); break;
                    case 'e': EdytujOsobe(); break;
                    case 'u': UsunOsobe(); break;
                    case 'l': ListaOsob(); break;
                    case 'h': WyswietlHistorie(); break;
                    case 'k': Koniec(); return;
                    default: Console.WriteLine("Nieznana opcja."); break;
                }
                Console.WriteLine("\nNaciśnij dowolny klawisz aby kontynuować...");
                Console.ReadKey(true);
            }
        }

        private static void WyswietlMenu()
        {
            Console.Clear();
            Console.WriteLine("=== MENU ===");
            Console.WriteLine("[D] Dodaj osobę");
            Console.WriteLine("[E] Edytuj osobę");
            Console.WriteLine("[U] Usuń osobę");
            Console.WriteLine("[L] Lista osób");
            Console.WriteLine("[H] Historia zmian");
            Console.WriteLine("[K] Koniec");
            Console.Write("Wybierz opcję (klawisz): ");
        }

        private static void DodajOsobe()
        {
            Console.WriteLine("\n--- Dodaj osobę ---");
            var p = new Person
            {
                Imie = Wczytaj("Imię: "),
                Nazwisko = Wczytaj("Nazwisko: "),
                Wiek = WczytajInt("Wiek: ")
            };
            _db.Persons.Add(p);
            _db.ChangeLogs.Add(new PersonChangeLog
            {
                PersonId = p.Id,
                Operation = "Create",
                OldData = null,
                NewData = Serialize(p)
            });
            _db.SaveChanges();
            Console.WriteLine("Dodano.");
        }

        private static void EdytujOsobe()
        {
            Console.WriteLine("\n--- Edytuj osobę ---");
            if (!_db.Persons.Any()) { Console.WriteLine("Brak osób."); return; }
            ListaOsob(false);
            var idText = Wczytaj("Podaj Id (GUID): ");
            if (!Guid.TryParse(idText, out var id)) { Console.WriteLine("Niepoprawny GUID."); return; }
            var p = _db.Persons.FirstOrDefault(x => x.Id == id);
            if (p == null) { Console.WriteLine("Nie znaleziono."); return; }
            var oldData = Serialize(p);
            var imie = Wczytaj($"Imię ({p.Imie}): ", true);
            var nazwisko = Wczytaj($"Nazwisko ({p.Nazwisko}): ", true);
            var wiekText = Wczytaj($"Wiek ({p.Wiek}): ", true);
            if (!string.IsNullOrWhiteSpace(imie)) p.Imie = imie;
            if (!string.IsNullOrWhiteSpace(nazwisko)) p.Nazwisko = nazwisko;
            if (!string.IsNullOrWhiteSpace(wiekText) && int.TryParse(wiekText, out var w)) p.Wiek = w;
            _db.ChangeLogs.Add(new PersonChangeLog
            {
                PersonId = p.Id,
                Operation = "Update",
                OldData = oldData,
                NewData = Serialize(p)
            });
            _db.SaveChanges();
            Console.WriteLine("Zaktualizowano.");
        }

        private static void UsunOsobe()
        {
            Console.WriteLine("\n--- Usuń osobę ---");
            if (!_db.Persons.Any()) { Console.WriteLine("Brak osób."); return; }
            ListaOsob(false);
            var idText = Wczytaj("Podaj Id (GUID) do usunięcia: ");
            if (!Guid.TryParse(idText, out var id)) { Console.WriteLine("Niepoprawny GUID."); return; }
            var p = _db.Persons.FirstOrDefault(x => x.Id == id);
            if (p == null) { Console.WriteLine("Nie znaleziono."); return; }
            var oldData = Serialize(p);
            _db.Persons.Remove(p);
            _db.ChangeLogs.Add(new PersonChangeLog
            {
                PersonId = p.Id,
                Operation = "Delete",
                OldData = oldData,
                NewData = null
            });
            _db.SaveChanges();
            Console.WriteLine("Usunięto.");
        }

        private static void ListaOsob(bool header = true)
        {
            if (header) Console.WriteLine("\n--- Lista osób ---");
            if (!_db.Persons.Any()) { Console.WriteLine("Brak osób."); return; }
            int i = 1;
            foreach (var p in _db.Persons.OrderBy(x => x.Nazwisko).ThenBy(x => x.Imie))
                Console.WriteLine($"{i++}. {p}");
        }

        private static void WyswietlHistorie()
        {
            Console.WriteLine("\n--- Historia zmian ---");
            var logs = _db.ChangeLogs.OrderByDescending(l => l.TimestampUtc).Take(200).ToList();
            if (!logs.Any()) { Console.WriteLine("Brak wpisów."); return; }
            foreach (var l in logs)
            {
                Console.WriteLine($"[{l.TimestampUtc:yyyy-MM-dd HH:mm:ss}] {l.Operation} PersonId={l.PersonId}\n  Old: {Truncate(l.OldData)}\n  New: {Truncate(l.NewData)}");
            }
        }

        private static void Koniec() => Console.WriteLine("\nZakończono.");

        private static string Wczytaj(string prompt, bool allowEmpty = false)
        {
            Console.Write(prompt);
            var txt = Console.ReadLine() ?? string.Empty;
            if (!allowEmpty)
            {
                while (string.IsNullOrWhiteSpace(txt))
                {
                    Console.Write("Wartość nie może być pusta. " + prompt);
                    txt = Console.ReadLine() ?? string.Empty;
                }
            }
            return txt.Trim();
        }

        private static int WczytajInt(string prompt)
        {
            while (true)
            {
                var s = Wczytaj(prompt);
                if (int.TryParse(s, out var v) && v >= 0) return v;
                Console.WriteLine("Podaj poprawną liczbę całkowitą >= 0.");
            }
        }

        private static string Serialize(Person p) => JsonSerializer.Serialize(new { p.Id, p.Imie, p.Nazwisko, p.Wiek });
        private static string Truncate(string? s) => string.IsNullOrEmpty(s) ? "(null)" : (s.Length <= 120 ? s : s.Substring(0, 117) + "...");
    }
}

// Przykład użycia w Program.cs:
// Helper.RunMenu();