Imports ApiProductos.Models
Imports ApiProductos.Repositories

Namespace Services

    ''' <summary>
    ''' Lógica de negocio. Usa los repositorios (recibidos por inyección de dependencias)
    ''' para acceder a los datos.
    ''' </summary>
    Public Class ProductoService
        Implements IProductoService

        Private ReadOnly _productos As IProductoRepository
        Private ReadOnly _categorias As ICategoriaRepository

        Public Sub New(productos As IProductoRepository, categorias As ICategoriaRepository)
            _productos = productos
            _categorias = categorias
        End Sub

        Public Function ObtenerTodosAsync() As Task(Of List(Of Producto)) _
            Implements IProductoService.ObtenerTodosAsync

            Return _productos.ObtenerTodosAsync()
        End Function

        Public Function ObtenerPorIdAsync(id As Integer) As Task(Of Producto) _
            Implements IProductoService.ObtenerPorIdAsync

            Return _productos.ObtenerPorIdAsync(id)
        End Function

        Public Async Function ObtenerPorCategoriaAsync(categoriaId As Integer) As Task(Of List(Of ProductoDto)) _
            Implements IProductoService.ObtenerPorCategoriaAsync

            ' Regla: si la categoría no existe, se informa con Nothing
            Dim existe = Await _categorias.ExisteAsync(categoriaId)
            If Not existe Then Return Nothing

            Dim productos = Await _productos.ObtenerPorCategoriaAsync(categoriaId)

            ' Proyección LINQ a DTO (si no hay productos, queda una lista vacía)
            Return (From p In productos
                    Select New ProductoDto With {
                        .Id = p.Id,
                        .Nombre = p.Nombre,
                        .Descripcion = p.Descripcion,
                        .Precio = p.Precio,
                        .Stock = p.Stock,
                        .CategoriaId = p.CategoriaId,
                        .CategoriaNombre = p.Categoria.Nombre
                    }).ToList()
        End Function

        Public Function BuscarPorNombreAsync(nombre As String) As Task(Of List(Of Producto)) _
            Implements IProductoService.BuscarPorNombreAsync

            Return _productos.BuscarPorNombreAsync(nombre.Trim())
        End Function

        Public Function BuscarPorPrecioMayorAAsync(importe As Decimal) As Task(Of List(Of Producto)) _
            Implements IProductoService.BuscarPorPrecioMayorAAsync

            Return _productos.BuscarPorPrecioMayorAAsync(importe)
        End Function

        Public Function ExisteCategoriaAsync(categoriaId As Integer) As Task(Of Boolean) _
            Implements IProductoService.ExisteCategoriaAsync

            Return _categorias.ExisteAsync(categoriaId)
        End Function

        Public Function ObtenerCategoriasAsync() As Task(Of List(Of CategoriaDto)) _
            Implements IProductoService.ObtenerCategoriasAsync

            Return _categorias.ObtenerTodasConCantidadAsync()
        End Function

        Public Async Function CrearAsync(producto As Producto) As Task(Of Producto) _
            Implements IProductoService.CrearAsync

            producto.Id = 0 ' lo genera la base de datos
            producto.FechaCreacion = DateTime.Now
            producto.Categoria = Nothing
            Await _productos.AgregarAsync(producto)
            Await _productos.GuardarCambiosAsync()
            Return producto
        End Function

        Public Async Function ActualizarAsync(id As Integer, producto As Producto) As Task(Of Boolean) _
            Implements IProductoService.ActualizarAsync

            Dim existente = Await _productos.ObtenerPorIdAsync(id)
            If existente Is Nothing Then Return False

            existente.Nombre = producto.Nombre
            existente.Descripcion = producto.Descripcion
            existente.Precio = producto.Precio
            existente.Stock = producto.Stock
            existente.CategoriaId = producto.CategoriaId

            Await _productos.GuardarCambiosAsync()
            Return True
        End Function

        Public Async Function EliminarAsync(id As Integer) As Task(Of Boolean) _
            Implements IProductoService.EliminarAsync

            Dim existente = Await _productos.ObtenerPorIdAsync(id)
            If existente Is Nothing Then Return False

            Await _productos.EliminarAsync(existente)
            Await _productos.GuardarCambiosAsync()
            Return True
        End Function

    End Class

End Namespace
