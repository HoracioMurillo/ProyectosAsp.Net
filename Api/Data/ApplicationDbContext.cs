using Microsoft.EntityFrameworkCore;
using PortafolioNet.Models;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

namespace PortafolioNet.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contacto> Contactos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }

}
