Imports ApiProductos.Models

Namespace Repositories

    ''' <summary>
    ''' Acceso a datos de productos (solo consultas y persistencia, sin reglas de negocio).
    ''' </summary>
    Public Interface IProductoRepository
        Function ObtenerTodosAsync() As Task(Of List(Of Producto))
        Function ObtenerPorIdAsync(id As Integer) As Task(Of Producto)
        Function ObtenerPorCategoriaAsync(categoriaId As Integer) As Task(Of List(Of Producto))
        Function BuscarPorNombreAsync(nombre As String) As Task(Of List(Of Producto))
        Function BuscarPorPrecioMayorAAsync(importe As Decimal) As Task(Of List(Of Producto))
        Function AgregarAsync(producto As Producto) As Task
        Function EliminarAsync(producto As Producto) As Task
        Function GuardarCambiosAsync() As Task
    End Interface

End Namespace
