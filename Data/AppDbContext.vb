Imports Microsoft.EntityFrameworkCore
Imports ApiProductos.Models

Namespace Data

    ''' <summary>
    ''' Contexto de Entity Framework: representa la sesión con la base de datos.
    ''' Las opciones (cadena de conexión, proveedor) llegan por inyección de dependencias.
    ''' </summary>
    Public Class AppDbContext
        Inherits DbContext

        Public Sub New(options As DbContextOptions(Of AppDbContext))
            MyBase.New(options)
        End Sub

        Public Property Productos As DbSet(Of Producto)
        Public Property Categorias As DbSet(Of Categoria)

        Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
            MyBase.OnModelCreating(modelBuilder)

            modelBuilder.Entity(Of Categoria)(
                Sub(e)
                    e.ToTable("Categorias")
                    e.HasKey(Function(c) c.Id)
                    e.Property(Function(c) c.Nombre).IsRequired().HasMaxLength(100)
                End Sub)

            modelBuilder.Entity(Of Producto)(
                Sub(e)
                    e.ToTable("Productos")
                    e.HasKey(Function(p) p.Id)
                    e.Property(Function(p) p.Nombre).IsRequired().HasMaxLength(100)
                    e.Property(Function(p) p.Descripcion).HasMaxLength(250)
                    e.Property(Function(p) p.Precio).HasPrecision(18, 2)

                    ' Relación: un Producto pertenece a una Categoria,
                    ' una Categoria tiene muchos Productos.
                    e.HasOne(Function(p) p.Categoria) _
                     .WithMany(Function(c) c.Productos) _
                     .HasForeignKey(Function(p) p.CategoriaId) _
                     .OnDelete(DeleteBehavior.Restrict)
                End Sub)

            ' ---- Datos iniciales ----
            ' Categoría 3 queda sin productos para probar la lista vacía.
            modelBuilder.Entity(Of Categoria)().HasData(
                New Categoria With {.Id = 1, .Nombre = "Periféricos"},
                New Categoria With {.Id = 2, .Nombre = "Monitores"},
                New Categoria With {.Id = 3, .Nombre = "Impresoras"})

            Dim fecha = New DateTime(2026, 1, 1)
            modelBuilder.Entity(Of Producto)().HasData(
                New Producto With {.Id = 1, .Nombre = "Teclado", .Descripcion = "Teclado USB", .Precio = 85000D, .Stock = 10, .CategoriaId = 1, .FechaCreacion = fecha},
                New Producto With {.Id = 2, .Nombre = "Mouse", .Descripcion = "Mouse óptico", .Precio = 45000D, .Stock = 25, .CategoriaId = 1, .FechaCreacion = fecha},
                New Producto With {.Id = 3, .Nombre = "Monitor 24""", .Descripcion = "Monitor Full HD", .Precio = 950000D, .Stock = 5, .CategoriaId = 2, .FechaCreacion = fecha},
                New Producto With {.Id = 4, .Nombre = "Monitor 27""", .Descripcion = "Monitor 2K", .Precio = 1650000D, .Stock = 3, .CategoriaId = 2, .FechaCreacion = fecha})
        End Sub

    End Class

End Namespace
