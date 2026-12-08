Imports ApiProductos.Models

Namespace Repositories

    Public Interface ICategoriaRepository
        Function ExisteAsync(id As Integer) As Task(Of Boolean)
        Function ObtenerTodasConCantidadAsync() As Task(Of List(Of CategoriaDto))
    End Interface

End Namespace
