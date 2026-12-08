# ApiProductos — CRUD con API REST en Visual Basic, Entity Framework e inyección de dependencias

API REST en **VB.NET (ASP.NET Core 8)** con **Entity Framework Core** y **SQL Server**,
organizada en capas **Controller → Service → Repository** conectadas por
**inyección de dependencias**. Incluye una relación **Categoría 1 — N Productos**
y consultas **LINQ** sobre esa relación.

## Estructura

```
ApiProductos/
├── Program.vb                          -> registro de servicios (DI) y arranque
├── appsettings.json                    -> cadena de conexión
├── Models/
│   ├── Producto.vb                     -> entidad (FK CategoriaId)
│   ├── Categoria.vb                    -> entidad (colección Productos)
│   └── ProductoDto.vb                  -> DTOs de respuesta
├── Data/AppDbContext.vb                -> DbContext, relación y datos iniciales
├── Repositories/
│   ├── IProductoRepository.vb / ProductoRepository.vb
│   └── ICategoriaRepository.vb / CategoriaRepository.vb
├── Services/
│   ├── IProductoService.vb / ProductoService.vb
├── Controllers/
│   ├── ProductosController.vb
│   └── CategoriasController.vb
└── ApiProductos.http                   -> peticiones de prueba
```

## Relación y consultas LINQ

En `AppDbContext.vb`:

```vb
e.HasOne(Function(p) p.Categoria) _
 .WithMany(Function(c) c.Productos) _
 .HasForeignKey(Function(p) p.CategoriaId)
```

Consulta por categoría en `ProductoRepository.vb`:

```vb
Dim consulta = From p In _contexto.Productos.AsNoTracking().Include(Function(x) x.Categoria)
               Where p.CategoriaId = categoriaId
               Order By p.Nombre
               Select p
```

## Endpoint de productos por categoría

`GET /api/producto/categoria/{categoriaId}`

| Caso                                        | Respuesta                         |
|---------------------------------------------|-----------------------------------|
| La categoría existe y tiene productos       | `200 OK` con la lista             |
| La categoría existe pero no tiene productos | `200 OK` con `[]`                 |
| La categoría no existe                      | `404 Not Found` con un mensaje    |
| Id menor o igual a 0                        | `400 Bad Request`                 |

Flujo:
1. **Controller** (`ObtenerPorCategoria`) valida el id y traduce el resultado a HTTP.
2. **Service** (`ObtenerPorCategoriaAsync`) comprueba si la categoría existe
   (si no, devuelve `Nothing`), pide los productos al repositorio y los proyecta a `ProductoDto`.
3. **Repository** (`ObtenerPorCategoriaAsync`) ejecuta la consulta LINQ con EF.

Respuesta de ejemplo para `/api/producto/categoria/2`:

```json
[
  { "id": 3, "nombre": "Monitor 24\"", "descripcion": "Monitor Full HD", "precio": 950000,
    "stock": 5, "categoriaId": 2, "categoriaNombre": "Monitores" },
  { "id": 4, "nombre": "Monitor 27\"", "descripcion": "Monitor 2K", "precio": 1650000,
    "stock": 3, "categoriaId": 2, "categoriaNombre": "Monitores" }
]
```

## Búsquedas con LINQ (Where, Contains y rangos)

| Endpoint | Consulta LINQ | Validaciones |
|---|---|---|
| `GET /api/productos/buscar?nombre=mon` | `Where(Function(p) p.Nombre.Contains(nombre))` | `400` "Debe ingresar un nombre" si está vacío |
| `GET /api/productos/precio?importe=50000` | `Where(Function(p) p.Precio > importe).OrderBy(Function(p) p.Precio).ThenBy(Function(p) p.Nombre)` — precio superior al importe, de menor a mayor | `400` si el importe es negativo |

Si no hay coincidencias, ambos devuelven `200` con `[]`.

## Datos iniciales para probar

| Id | Categoría   | Productos               |
|----|-------------|-------------------------|
| 1  | Periféricos | Teclado, Mouse          |
| 2  | Monitores   | Monitor 24", Monitor 27"|
| 3  | Impresoras  | (ninguno)               |

En Swagger probá con `2`, `1`, `3` (lista vacía), `99` (404) y `0` (400).
`GET /api/categorias` muestra las categorías con su cantidad de productos.

## Ejecutar

1. Abrí `ApiProductos.sln` en Visual Studio 2022 (o `dotnet run` en la carpeta).
2. Si no usás LocalDB, cambiá la cadena `Conexion` en `appsettings.json`.
3. Presioná F5 → Swagger en `https://localhost:7080/swagger`.

La base (`IpdmProductosCategoriasDb`) y sus tablas se crean solas al iniciar con
`EnsureCreated()`. **Importante:** `EnsureCreated()` no modifica una base que ya
existe. Si cambiás el modelo, borrá la base (o cambiá su nombre en la cadena de
conexión) para que se vuelva a crear.

## Nota sobre migraciones

Se usa `EnsureCreated()` porque las herramientas de migraciones de EF Core
generan código en C#. Para migraciones en VB existe el paquete
`EntityFrameworkCore.VisualBasic`; con él, reemplazá `EnsureCreated()` por `Migrate()`.
