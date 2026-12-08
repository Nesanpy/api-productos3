Namespace Models

    ''' <summary>
    ''' Datos que devuelve la consulta por categoría
    ''' (incluye el nombre de la categoría obtenido a través de la relación).
    ''' </summary>
    Public Class ProductoDto
        Public Property Id As Integer
        Public Property Nombre As String
        Public Property Descripcion As String
        Public Property Precio As Decimal
        Public Property Stock As Integer
        Public Property CategoriaId As Integer
        Public Property CategoriaNombre As String
    End Class

    ''' <summary>
    ''' Categoría con la cantidad de productos que tiene.
    ''' </summary>
    Public Class CategoriaDto
        Public Property Id As Integer
        Public Property Nombre As String
        Public Property CantidadProductos As Integer
    End Class

End Namespace
