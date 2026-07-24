using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BibliothequeApi.Models
{
    public class BibliothequeContext : DbContext
    {
        public BibliothequeContext(DbContextOptions<BibliothequeContext> options)
            : base(options)
        {
        }

        // Chaque DbSet = une table dans la base de données
        public DbSet<Livre> Livres { get; set; }

        public DbSet<Utilisateur> Utilisateurs { get; set; }
    }
}