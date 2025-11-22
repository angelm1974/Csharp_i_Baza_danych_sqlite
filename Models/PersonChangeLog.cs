using System;

namespace BazaDanych.Models
{
    public class PersonChangeLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PersonId { get; set; }
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
        public string Operation { get; set; } = string.Empty; // Create / Update / Delete
        public string? OldData { get; set; }
        public string? NewData { get; set; }
    }
}
