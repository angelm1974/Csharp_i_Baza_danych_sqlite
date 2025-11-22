using System;

namespace BazaDanych.Models
{
    public class Person
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Imie { get; set; } = string.Empty;
        public string Nazwisko { get; set; } = string.Empty;
        public int Wiek { get; set; }
        public override string ToString() => $"{Imie} {Nazwisko}, Wiek: {Wiek}, Id: {Id}";
    }
}
