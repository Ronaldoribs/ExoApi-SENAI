using Exo.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Exo.WebApi.Contexts
{
    public class ExoContext : DbContext
    {
        public ExoContext()
        {
        }

        public ExoContext(DbContextOptions<ExoContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseInMemoryDatabase("ExoApi");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { Id = 1, Email = "email@sp.br", Senha = "1234" },
                new Usuario { Id = 2, Email = "email_dois@sp.br", Senha = "1234" }
            );

            modelBuilder.Entity<Projeto>().HasData(
                new Projeto { Id = 1, NomeDoProjeto = "Projeto A - Obras BR", Area = "Construção Civil", Status = true },
                new Projeto { Id = 2, NomeDoProjeto = "Projeto B - SENAI Fest", Area = "Eventos", Status = false },
                new Projeto { Id = 3, NomeDoProjeto = "Projeto C - Hackathon Fest", Area = "Eventos", Status = true }
            );
        }

        public DbSet<Projeto> Projetos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}