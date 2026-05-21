using Microsoft.EntityFrameworkCore;
using FilmArsivi.Models;

namespace FilmArsivi.Data;

// AppDbContext, uygulamamızın veritabanı bağlamıdır.
// EF Core bu sınıf aracılığıyla SQLite dosyasına bağlanır ve sorguları yönetir.
public class AppDbContext : DbContext
{
    // base(options) → üst sınıfa (DbContext) bağlantı ayarlarını iletir
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Movies → veritabanındaki "Movies" tablosunu temsil eder.
    // DbSet<Movie> sayesinde _context.Movies.ToList() gibi sorgular yazabiliriz.
    public DbSet<Movie> Movies { get; set; }
}
