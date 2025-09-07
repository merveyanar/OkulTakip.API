
using Microsoft.EntityFrameworkCore;

public class OkulDbContext : DbContext
{
    public OkulDbContext(DbContextOptions<OkulDbContext> options) : base(options) { }

    public DbSet<Ogrenci> Ogrenciler { get; set; }
    public DbSet<Ogretmen> Ogretmenler { get; set; }
    public DbSet<Ders> Dersler { get; set; }
    public DbSet<OgrenciDers> OgrenciDersler { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OgrenciDers>()
            .HasKey(od => new { od.OgrenciId, od.DersId });

        modelBuilder.Entity<OgrenciDers>()
            .HasOne(od => od.Ogrenci)
            .WithMany(o => o.OgrenciDersler)
            .HasForeignKey(od => od.OgrenciId);

        modelBuilder.Entity<OgrenciDers>()
            .HasOne(od => od.Ders)
            .WithMany(d => d.OgrenciDersler)
            .HasForeignKey(od => od.DersId);
    }
}
