Imports System.ComponentModel.DataAnnotations
Imports System.Text.Json.Serialization

Namespace Models

    ''' <summary>
    ''' Categoría de productos. Relación 1 a N: una categoría tiene muchos productos.
    ''' </summary>
    Public Class Categoria

        Public Property Id As Integer

        <Required>
        <StringLength(100)>
        Public Property Nombre As String = String.Empty

        ' Propiedad de navegación (lado "muchos" de la relación).
        ' Se ignora en JSON para evitar ciclos Categoria -> Productos -> Categoria.
        <JsonIgnore>
        Public Property Productos As List(Of Producto) = New List(Of Producto)()

    End Class

End Namespace
