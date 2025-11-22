using Microsoft.EntityFrameworkCore;
using BazaDanych.Models;

namespace BazaDanych.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Person> Persons => Set<Person>();
        public DbSet<PersonChangeLog> ChangeLogs => Set<PersonChangeLog>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=person.db");
            }
        }
    }
}
