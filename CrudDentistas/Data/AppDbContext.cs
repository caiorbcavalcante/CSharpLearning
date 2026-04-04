using Microsoft.EntityFrameworkCore;
using CrudDentistas.Models;

namespace CrudDentistas.Data;
// representa o banco de dados
public class AppDbContext : DbContext // classe que herda de dbcontext  (:)
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Dentista> Dentistas { get; set; }
}