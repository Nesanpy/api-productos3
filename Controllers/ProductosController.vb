Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports ApiProductos.Models
Imports ApiProductos.Services

Namespace Controllers

    ''' <summary>
    ''' API REST de productos:
    '''   GET    api/productos                      -> lista todos
    '''   GET    api/productos/{id}                 -> obtiene uno
    '''   GET    api/producto/categoria/{id}        -> productos de una categoría
    '''   GET    api/productos/buscar?nombre=x      -> búsqueda por nombre
    '''   GET    api/productos/precio?importe=x     -> precio mayor al importe (orden ascendente)
    '''   POST   api/productos                      -> crea
    '''   PUT    api/productos/{id}                 -> actualiza
    '''   DELETE api/productos/{id}                 -> elimina
    ''' </summary>
    <ApiController>
    <Route("api/[controller]")>
    Public Class ProductosController
        Inherits ControllerBase

        Private ReadOnly _servicio As IProductoService

        ' ASP.NET Core inyecta aquí la implementación registrada en Program.vb
        Public Sub New(servicio As IProductoService)
            _servicio = servicio
        End Sub

        <HttpGet>
        Public Async Function ObtenerTodos() As Task(Of IActionResult)
            Dim lista = Await _servicio.ObtenerTodosAsync()
            Return Ok(lista)
        End Function

        <HttpGet("{id:int}")>
        Public Async Function ObtenerPorId(id As Integer) As Task(Of IActionResult)
            Dim producto = Await _servicio.ObtenerPorIdAsync(id)
            If producto Is Nothing Then Return NotFound(New With {.mensaje = $"No existe el producto {id}"})
            Return Ok(producto)
        End Function

        ''' <summary>
        ''' Productos de una categoría.
        ''' 200 + lista (vacía si la categoría no tiene productos);
        ''' 404 si la categoría no existe; 400 si el id no es válido.
        ''' </summary>
        <HttpGet("/api/producto/categoria/{categoriaId:int}")>
        <ProducesResponseType(GetType(List(Of ProductoDto)), StatusCodes.Status200OK)>
        <ProducesResponseType(StatusCodes.Status400BadRequest)>
        <ProducesResponseType(StatusCodes.Status404NotFound)>
        Public Async Function ObtenerPorCategoria(categoriaId As Integer) As Task(Of IActionResult)
            If categoriaId <= 0 Then
                Return BadRequest(New With {.mensaje = "El id de categoría debe ser mayor a 0"})
            End If

            Dim productos = Await _servicio.ObtenerPorCategoriaAsync(categoriaId)
            If productos Is Nothing Then
                Return NotFound(New With {.mensaje = $"No existe la categoría {categoriaId}"})
            End If

            Return Ok(productos)
        End Function

        ''' <summary>
        ''' Busca productos cuyo nombre contenga el texto. Ej: GET api/productos/buscar?nombre=mon
        ''' 200 con la lista (vacía si no hay coincidencias); 400 si no se ingresa un nombre.
        ''' </summary>
        <HttpGet("buscar")>
        Public Async Function Buscar(<FromQuery> nombre As String) As Task(Of IActionResult)
            If String.IsNullOrWhiteSpace(nombre) Then
                Return BadRequest(New With {.mensaje = "Debe ingresar un nombre"})
            End If

            Dim productos = Await _servicio.BuscarPorNombreAsync(nombre)
            Return Ok(productos)
        End Function

        ''' <summary>
        ''' Productos con precio superior al importe, ordenados de menor a mayor precio.
        ''' Ej: GET api/productos/precio?importe=50000
        ''' 200 con la lista (vacía si ninguno supera el importe); 400 si el importe es negativo.
        ''' </summary>
        <HttpGet("precio")>
        Public Async Function BuscarPorPrecio(<FromQuery> importe As Decimal) As Task(Of IActionResult)
            If importe < 0 Then
                Return BadRequest(New With {.mensaje = "El importe no puede ser negativo"})
            End If

            Dim productos = Await _servicio.BuscarPorPrecioMayorAAsync(importe)
            Return Ok(productos)
        End Function

        <HttpPost>
        Public Async Function Crear(<FromBody> producto As Producto) As Task(Of IActionResult)
            Dim categoriaValida = Await _servicio.ExisteCategoriaAsync(producto.CategoriaId)
            If Not categoriaValida Then
                Return BadRequest(New With {.mensaje = $"No existe la categoría {producto.CategoriaId}"})
            End If

            Dim creado = Await _servicio.CrearAsync(producto)
            Return CreatedAtAction(NameOf(ObtenerPorId), New With {.id = creado.Id}, creado)
        End Function

        <HttpPut("{id:int}")>
        Public Async Function Actualizar(id As Integer, <FromBody> producto As Producto) As Task(Of IActionResult)
            Dim categoriaValida = Await _servicio.ExisteCategoriaAsync(producto.CategoriaId)
            If Not categoriaValida Then
                Return BadRequest(New With {.mensaje = $"No existe la categoría {producto.CategoriaId}"})
            End If

            Dim actualizado = Await _servicio.ActualizarAsync(id, producto)
            If Not actualizado Then Return NotFound(New With {.mensaje = $"No existe el producto {id}"})
            Return NoContent()
        End Function

        <HttpDelete("{id:int}")>
        Public Async Function Eliminar(id As Integer) As Task(Of IActionResult)
            Dim eliminado = Await _servicio.EliminarAsync(id)
            If Not eliminado Then Return NotFound(New With {.mensaje = $"No existe el producto {id}"})
            Return NoContent()
        End Function

    End Class

End Namespace
