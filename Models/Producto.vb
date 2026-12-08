Imports System.ComponentModel.DataAnnotations
Imports System.Text.Json.Serialization

Namespace Models

    ''' <summary>
    ''' Entidad que Entity Framework mapea a la tabla "Productos".
    ''' </summary>
    Public Class Producto

        Public Property Id As Integer

        <Required(ErrorMessage:="El nombre es obligatorio")>
        <StringLength(100)>
        Public Property Nombre As String = String.Empty

        <StringLength(250)>
        Public Property Descripcion As String

        <Range(0.0R, 999999999.0R, ErrorMessage:="El precio no puede ser negativo")>
        Public Property Precio As Decimal

        <Range(0, Integer.MaxValue, ErrorMessage:="El stock no puede ser negativo")>
        Public Property Stock As Integer

        Public Property FechaCreacion As DateTime = DateTime.Now

        ' Clave foránea hacia Categoria
        <Range(1, Integer.MaxValue, ErrorMessage:="Debe indicar una categoría válida")>
        Public Property CategoriaId As Integer

        ' Propiedad de navegación (lado "uno" de la relación)
        <JsonIgnore>
        Public Property Categoria As Categoria

    End Class

End Namespace
