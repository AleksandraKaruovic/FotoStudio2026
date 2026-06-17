using Microsoft.EntityFrameworkCore;

namespace BibliotekaKlasa.EF
{
    public class FotoStudioDbContext : DbContext
    {
        public FotoStudioDbContext(DbContextOptions<FotoStudioDbContext> options)
            : base(options)
        {
        }

        public DbSet<TipUslugeEntity> TipoviUsluga { get; set; }
    }
}