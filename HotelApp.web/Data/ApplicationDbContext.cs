using HotelApp.web.Models;
using HotelApp.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.web.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TipCamera> TipuriCamere { get; set; }
        public DbSet<Camera> Camere { get; set; }
        public DbSet<Client> Clienti { get; set; }
        public DbSet<Rezervare> Rezervari { get; set; }
        public DbSet<Factura> Facturi { get; set; }
    }
}