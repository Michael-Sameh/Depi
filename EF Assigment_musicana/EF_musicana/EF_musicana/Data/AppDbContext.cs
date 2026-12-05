using EF_musicana.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_musicana.Data
{
    internal class AppDbContext :DbContext
    {
        public DbSet<Musician> musicians { get; set; }
        public DbSet<Album> albums { get; set; }
        public DbSet<Instrument> instruments { get; set; }
        public DbSet<Instrument_Musician> instrument_musician { get; set; }
        public DbSet<Musician_Song> musician_song { get; set; }
        public DbSet<Song> song { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;database=musicana;Trusted_Connection=True;Trust Server Certificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Instrument>().HasKey(n => n.Name);
            modelBuilder.Entity<Song>().HasKey(t => t.Title);
            modelBuilder.Entity<Musician_Song>().HasKey(n => new { n.Musician_Id, n.Song_Title });
            modelBuilder.Entity<Instrument_Musician>().HasKey(n => new {n.Musician_Id,n.Instrument_Name});
        }
    }
}
