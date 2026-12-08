Imports Microsoft.AspNetCore.Mvc
Imports ApiProductos.Services

Namespace Controllers

    ''' <summary>
    ''' GET api/categorias -> categorías con su cantidad de productos
    ''' (útil para saber qué ids probar en Swagger).
    ''' </summary>
    <ApiController>
    <Route("api/[controller]")>
    Public Class CategoriasController
        Inherits ControllerBase

        Private ReadOnly _servicio As IProductoService

        Public Sub New(servicio As IProductoService)
            _servicio = servicio
        End Sub

        <HttpGet>
        Public Async Function ObtenerTodas() As Task(Of IActionResult)
            Return Ok(Await _servicio.ObtenerCategoriasAsync())
        End Function

    End Class

End Namespace
