using Microsoft.EntityFrameworkCore;

public class BibliotecaContext(DbContextOptions<BibliotecaContext> options) : DbContext(options)
{
    public DbSet<Biblioteca.Models.Libro> Libro { get; set; } = default!;
    public DbSet<Biblioteca.Models.Autor> Autor { get; set; } = default!;
}
