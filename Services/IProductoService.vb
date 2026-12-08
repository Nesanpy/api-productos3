Imports ApiProductos.Models

Namespace Services

    ''' <summary>
    ''' Contrato del servicio. El controlador depende de esta interfaz,
    ''' no de la clase concreta (inyección de dependencias).
    ''' </summary>
    Public Interface IProductoService
        Function ObtenerTodosAsync() As Task(Of List(Of Producto))
        Function ObtenerPorIdAsync(id As Integer) As Task(Of Producto)

        ''' <summary>
        ''' Devuelve los productos de la categoría, una lista vacía si la categoría
        ''' existe pero no tiene productos, o Nothing si la categoría no existe.
        ''' </summary>
        Function ObtenerPorCategoriaAsync(categoriaId As Integer) As Task(Of List(Of ProductoDto))

        Function BuscarPorNombreAsync(nombre As String) As Task(Of List(Of Producto))
        Function BuscarPorPrecioMayorAAsync(importe As Decimal) As Task(Of List(Of Producto))

        Function ExisteCategoriaAsync(categoriaId As Integer) As Task(Of Boolean)
        Function ObtenerCategoriasAsync() As Task(Of List(Of CategoriaDto))

        Function CrearAsync(producto As Producto) As Task(Of Producto)
        Function ActualizarAsync(id As Integer, producto As Producto) As Task(Of Boolean)
        Function EliminarAsync(id As Integer) As Task(Of Boolean)
    End Interface

End Namespace
