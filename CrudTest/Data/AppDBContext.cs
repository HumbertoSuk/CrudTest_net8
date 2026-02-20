using CrudTest.Models;
using Microsoft.EntityFrameworkCore;


namespace CrudTest.Data
{
    //Heredar DbContext
    public class AppDBContext : DbContext
    {
        // Constructor recibe cadena de conexion para el provicer
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }

        //DbSet de cada Tabla
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Orden> Ordenes { get; set; }
        public DbSet<OrdenItem> OrdenItems { get; set; }


        //Mapeo del ORM para 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // A) Enum -> string (en SQL se guarda como "Pendiente" en vez de 0)
            modelBuilder.Entity<Orden>()
                .Property(o => o.Estado)
                .HasConversion<string>()
                .HasMaxLength(20);

            // B) Relación: Producto pertenece a una Categoria
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)      // Producto tiene UNA Categoria
                .WithMany(c => c.Productos)    // Categoria tiene MUCHOS Productos
                .HasForeignKey(p => p.CategoriaId) // FK real en Producto
                .OnDelete(DeleteBehavior.Restrict); // no borres productos si borras categoria

            // C) Relación: Orden tiene muchos OrdenItem
            modelBuilder.Entity<OrdenItem>()
                .HasOne(oi => oi.Orden)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrdenId)
                .OnDelete(DeleteBehavior.Cascade); // si borras Orden, borra sus items

            // D) Relación: OrdenItem usa un Producto
            modelBuilder.Entity<OrdenItem>()
                .HasOne(oi => oi.Producto)
                .WithMany(p => p.OrdenItems)
                .HasForeignKey(oi => oi.ProductoId)
                .OnDelete(DeleteBehavior.Restrict); // no borres producto si está en items
        }
    }
}