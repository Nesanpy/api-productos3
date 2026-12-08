Imports Microsoft.EntityFrameworkCore
Imports ApiProductos.Data
Imports ApiProductos.Models

Namespace Repositories

    Public Class CategoriaRepository
        Implements ICategoriaRepository

        Private ReadOnly _contexto As AppDbContext

        Public Sub New(contexto As AppDbContext)
            _contexto = contexto
        End Sub

        Public Async Function ExisteAsync(id As Integer) As Task(Of Boolean) _
            Implements ICategoriaRepository.ExisteAsync

            Return Await _contexto.Categorias.AnyAsync(Function(c) c.Id = id)
        End Function

        ''' <summary>
        ''' Lista de categorías con la cantidad de productos de cada una,
        ''' recorriendo la relación Categoria -> Productos.
        ''' </summary>
        Public Async Function ObtenerTodasConCantidadAsync() As Task(Of List(Of CategoriaDto)) _
            Implements ICategoriaRepository.ObtenerTodasConCantidadAsync

            Dim consulta = From c In _contexto.Categorias.AsNoTracking()
                           Order By c.Id
                           Select New CategoriaDto With {
                               .Id = c.Id,
                               .Nombre = c.Nombre,
                               .CantidadProductos = c.Productos.Count()
                           }

            Return Await consulta.ToListAsync()
        End Function

    End Class

End Namespace
