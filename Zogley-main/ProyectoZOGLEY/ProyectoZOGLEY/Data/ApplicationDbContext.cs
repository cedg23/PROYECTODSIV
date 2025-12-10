using Microsoft.EntityFrameworkCore;
using ProyectoZOGLEY.Models;
using ProyectoZOGLEY.Models.DTOS;

namespace ProyectoZOGLEY.Data
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Tabla de usuarios registrados en el sistema.
        /// </summary>
        public DbSet<UserInfo> DatosUsuarios { get; set; }

        /// <summary>
        /// Tabla de productos de ropa.
        /// </summary>
        public DbSet<ProductosRopa> Productos { get; set; }

        /// <summary>
        /// Tabla del inventario de productos (stock).
        /// </summary>
        public DbSet<InventarioProductos> InventarioProductos { get; set; }

        /// <summary>
        /// Tabla de categorías de ropa.
        /// </summary>
        public DbSet<CategoriaRopa> CategoriaRopa { get; set; }

        /// <summary>
        /// Tabla de ofertas a productos.
        /// </summary>
        public DbSet<Ofertas> OfertasRopa { get; set; }

        /// <summary>
        /// Tabla de los pedidos realizados.
        /// </summary>
        public DbSet<Pedido> Pedidos { get; set; }

        /// <summary>
        /// Detalle de los pedidos realizados.
        /// </summary>
        public DbSet<DetallePedido> DetallePedidos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la tabla UsuariosInfo
            modelBuilder.Entity<UserInfo>(entity =>
            {
                entity.ToTable("UsuariosInfo");

                entity.HasKey(e => e.IdUsuario);
                entity.Property(e => e.IdUsuario).ValueGeneratedOnAdd();

                entity.Property(e => e.NombreApellido).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Telefono).HasMaxLength(9);
                entity.Property(e => e.Contrasenia).HasMaxLength(200);
                entity.Property(e => e.Rol).HasMaxLength(50);
            });

            // Configuración de categorías de ropa con relación 1-N a productos
            modelBuilder.Entity<CategoriaRopa>(entity =>
            {
                entity.ToTable("CategoriaRopa");

                entity.HasKey(e => e.IdCategoria);
                entity.Property(e => e.IdCategoria).ValueGeneratedOnAdd();

                entity.Property(e => e.NombreCategoria).IsRequired().HasMaxLength(50);

                entity.HasMany(c => c.Productos)
                      .WithOne(p => p.Categoria)
                      .HasForeignKey(p => p.IdCategoria)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_ProductosRopa_CategoriaRopa");
            });

            // Configuración de los productos de ropa y sus relaciones
            modelBuilder.Entity<ProductosRopa>(entity =>
            {
                entity.ToTable("ProductosRopa");

                entity.HasKey(e => e.IdProducto);
                entity.Property(e => e.IdProducto).ValueGeneratedOnAdd();

                entity.Property(e => e.NombreProducto).HasMaxLength(100);
                entity.Property(e => e.Genero).HasMaxLength(20);
                entity.Property(e => e.Precio).HasColumnType("decimal(10,2)");
                entity.Property(e => e.EnlaceIMG).HasMaxLength(300);
                entity.Property(e => e.FechaCreacion).HasColumnType("date");

                entity.HasOne(e => e.Categoria)
                      .WithMany(c => c.Productos)
                      .HasForeignKey(e => e.IdCategoria)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_ProductosRopa_CategoriaRopa");

                entity.HasMany(e => e.Ofertas)
                      .WithOne(o => o.Producto)
                      .HasForeignKey(o => o.IdProducto)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_Ofertas_ProductosRopa");
            });

            // Configuración de inventario con relación 1-1 a productos
            modelBuilder.Entity<InventarioProductos>(entity =>
            {
                entity.ToTable("InventarioProductos");

                entity.HasKey(e => e.IdInventario);
                entity.Property(e => e.IdInventario).ValueGeneratedOnAdd();

                entity.Property(e => e.IdProducto).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Stock).IsRequired();

                entity.HasOne(d => d.Producto)
                      .WithOne(p => p.Inventario)
                      .HasForeignKey<InventarioProductos>(d => d.IdProducto)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_InventarioProductos_ProductosRopa");
            });

            // Configuración de ofertas aplicadas a productos
            modelBuilder.Entity<Ofertas>(entity =>
            {
                entity.ToTable("Ofertas");

                entity.HasKey(e => e.IdOferta);
                entity.Property(e => e.IdOferta).ValueGeneratedOnAdd();

                entity.Property(e => e.IdProducto).IsRequired();
                entity.Property(e => e.DescuentoMonto).HasColumnType("decimal(10,2)").IsRequired();
                entity.Property(e => e.Activa).HasDefaultValue(true);

                entity.HasOne(d => d.Producto)
                      .WithMany(p => p.Ofertas)
                      .HasForeignKey(d => d.IdProducto)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de pedidos y detalles
            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.ToTable("Pedido");

                entity.HasKey(x => x.IdPedido);

                entity.Property(x => x.TipoEntrega).IsRequired();
                entity.Property(x => x.Total).HasColumnType("decimal(10,2)");

                entity.HasMany(x => x.Detalles)
                      .WithOne(x => x.Pedido)
                      .HasForeignKey(x => x.IdPedido);
            });

            modelBuilder.Entity<DetallePedido>(entity =>
            {
                entity.ToTable("DetallePedido");

                entity.HasKey(x => x.IdDetalle);

                entity.Property(x => x.PrecioUnitario).HasColumnType("decimal(10,2)");
                entity.Property(x => x.Talla).HasMaxLength(50);
            });

            // Configuración de DTOs (sin key)
            modelBuilder.Entity<ProductosRopaDTO>(entity =>
            {
                entity.HasNoKey();
                entity.Property(e => e.Precio).HasColumnType("decimal(10,2)");
            });

            modelBuilder.Entity<IngresosMesDTO>(entity =>
            {
                entity.HasNoKey();
                entity.Property(e => e.Mes).HasMaxLength(20);
                entity.Property(e => e.Año).IsRequired();
                entity.Property(e => e.IngresosTotales).HasColumnType("decimal(10,2)");
            });

            modelBuilder.Entity<VentasDiaDTO>(entity =>
            {
                entity.HasNoKey();
                entity.Property(e => e.Totales).IsRequired();
            });

            modelBuilder.Entity<VentasAgrupadasDTO>(entity =>
            {
                entity.HasNoKey();
                entity.Property(e => e.PrecioIndividual).HasColumnType("decimal(10,2)");
                entity.Property(e => e.TotalGenerado).HasColumnType("decimal(10,2)");
            });

            modelBuilder.Entity<UsuariosInfoCompletaDTO>(entity =>
            {
                entity.HasNoKey();
                entity.Property(e => e.NombreApellido).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Telefono).HasMaxLength(9);
                entity.Property(e => e.Rol).HasMaxLength(50);
            });

            modelBuilder.Entity<ProductosSimpleDTO>(entity =>
            {
                entity.HasNoKey();
                entity.Property(e => e.NombreProducto).HasMaxLength(100);
                entity.Property(e => e.Genero).HasMaxLength(20);
                entity.Property(e => e.Categoria).HasMaxLength(100);
                entity.Property(e => e.Precio).HasColumnType("decimal(10,2)");
                entity.Property(e => e.EnlaceIMG).HasMaxLength(300);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
