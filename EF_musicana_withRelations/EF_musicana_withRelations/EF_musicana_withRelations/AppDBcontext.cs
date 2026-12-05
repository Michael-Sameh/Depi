using EF_musicana_withRelations.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_musicana_withRelations
{
    internal class AppDBcontext : DbContext
    {
        public DbSet<musician> musicians { get; set; }
        public DbSet<song> song { get; set; }
        public DbSet<instrument> instrument { get; set; }
        public DbSet<album> album { get; set; }

        public DbSet<MusicianSong> MusicianSongs { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;database=musicana_withRelations;Trusted_Connection=True;Trust Server Certificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBcontext).Assembly);
        }
    }
}
