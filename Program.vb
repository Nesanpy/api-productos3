Imports Microsoft.AspNetCore.Builder
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.Extensions.Configuration
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting
Imports ApiProductos.Data
Imports ApiProductos.Repositories
Imports ApiProductos.Services

Module Program

    Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)

        ' ---- Registro de servicios (contenedor de inyección de dependencias) ----

        ' 1) Entity Framework: el DbContext con la cadena de conexión de appsettings.json
        Dim cadena = builder.Configuration.GetConnectionString("Conexion")
        builder.Services.AddDbContext(Of AppDbContext)(Sub(opciones) opciones.UseSqlServer(cadena))

        ' 2) Repositorios (acceso a datos)
        builder.Services.AddScoped(Of IProductoRepository, ProductoRepository)()
        builder.Services.AddScoped(Of ICategoriaRepository, CategoriaRepository)()

        ' 3) Servicio (lógica de negocio): cada vez que alguien pida IProductoService,
        '    se entrega un ProductoService (una instancia por petición HTTP)
        builder.Services.AddScoped(Of IProductoService, ProductoService)()

        ' 4) Controladores y Swagger
        builder.Services.AddControllers()
        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen()

        Dim app = builder.Build()

        ' Crea la base de datos y la tabla si todavía no existen
        Using scope = app.Services.CreateScope()
            Dim contexto = scope.ServiceProvider.GetRequiredService(Of AppDbContext)()
            contexto.Database.EnsureCreated()
        End Using

        ' ---- Pipeline HTTP ----
        If app.Environment.IsDevelopment() Then
            app.UseSwagger()
            app.UseSwaggerUI()
        End If

        app.UseHttpsRedirection()
        app.UseAuthorization()
        app.MapControllers()

        app.Run()
    End Sub

End Module
