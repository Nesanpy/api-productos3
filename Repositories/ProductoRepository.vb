Imports Microsoft.EntityFrameworkCore
Imports ApiProductos.Data
Imports ApiProductos.Models

Namespace Repositories

    Public Class ProductoRepository
        Implements IProductoRepository

        Private ReadOnly _contexto As AppDbContext

        Public Sub New(contexto As AppDbContext)
            _contexto = contexto
        End Sub

        Public Async Function ObtenerTodosAsync() As Task(Of List(Of Producto)) _
            Implements IProductoRepository.ObtenerTodosAsync

            Return Await _contexto.Productos.AsNoTracking().OrderBy(Function(p) p.Id).ToListAsync()
        End Function

        Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of Producto) _
            Implements IProductoRepository.ObtenerPorIdAsync

            Return Await _contexto.Productos.FirstOrDefaultAsync(Function(p) p.Id = id)
        End Function

        ''' <summary>
        ''' Productos de una categoría. Usa una consulta LINQ que filtra por la
        ''' clave foránea e incluye la categoría relacionada (JOIN en SQL).
        ''' </summary>
        Public Async Function ObtenerPorCategoriaAsync(categoriaId As Integer) As Task(Of List(Of Producto)) _
            Implements IProductoRepository.ObtenerPorCategoriaAsync

            Dim consulta = From p In _contexto.Productos.AsNoTracking().Include(Function(x) x.Categoria)
                           Where p.CategoriaId = categoriaId
                           Order By p.Nombre
                           Select p

            Return Await consulta.ToListAsync()
        End Function

        ''' <summary>
        ''' Productos cuyo nombre contiene el texto recibido (Where + Contains → LIKE '%texto%').
        ''' </summary>
        Public Async Function BuscarPorNombreAsync(nombre As String) As Task(Of List(Of Producto)) _
            Implements IProductoRepository.BuscarPorNombreAsync

            Dim productos = Await _contexto.Productos.AsNoTracking() _
                .Where(Function(p) p.Nombre.Contains(nombre)) _
                .OrderBy(Function(p) p.Nombre) _
                .ToListAsync()

            Return productos
        End Function

        ''' <summary>
        ''' Productos con precio superior al importe recibido,
        ''' ordenados por precio de menor a mayor (y por nombre si empatan).
        ''' </summary>
        Public Async Function BuscarPorPrecioMayorAAsync(importe As Decimal) As Task(Of List(Of Producto)) _
            Implements IProductoRepository.BuscarPorPrecioMayorAAsync

            Dim productos = Await _contexto.Productos.AsNoTracking() _
                .Where(Function(p) p.Precio > importe) _
                .OrderBy(Function(p) p.Precio) _
                .ThenBy(Function(p) p.Nombre) _
                .ToListAsync()

            Return productos
        End Function

        Public Async Function AgregarAsync(producto As Producto) As Task _
            Implements IProductoRepository.AgregarAsync

            Await _contexto.Productos.AddAsync(producto)
        End Function

        Public Function EliminarAsync(producto As Producto) As Task _
            Implements IProductoRepository.EliminarAsync

            _contexto.Productos.Remove(producto)
            Return Task.CompletedTask
        End Function

        Public Async Function GuardarCambiosAsync() As Task _
            Implements IProductoRepository.GuardarCambiosAsync

            Await _contexto.SaveChangesAsync()
        End Function

    End Class

End Namespace
