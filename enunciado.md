# Reto — Persistencia de datos y contenedores

**Versión B — Pedidos**  
**Curso:** 2.º DAW  
**Duración:** 3 horas  
**Puntuación máxima:** 10 puntos

## Contexto
Se proporciona una API REST para la gestión de pedidos. El controlador, el modelo, el DTO y la interfaz `IPedidoRepository` ya están hechos. Tu trabajo es el control de versiones, la infraestructura, la conexión y la **capa de repositorio**, que debes crear tú.

## Indicaciones
- Reto individual. Se permite consultar apuntes, documentación y reutilizar ejercicios de clase.
- No se permite utilizar IA generativa ni comunicarse con otros compañeros.
- Utiliza ADO.NET (Microsoft.Data.SqlClient), operaciones asíncronas, gestión adecuada de recursos y consultas parametrizadas cuando corresponda. No se permiten ORM.
- La API se ejecuta en el equipo anfitrión; no es necesario contenerizarla. No se exige una versión concreta de SQL Server.
- El proyecto es .NET 8. Si tu equipo tiene otro SDK, cambia `TargetFramework` en el `.csproj`.
- Realiza los commits y las fusiones de forma progresiva, a medida que terminas cada ejercicio. Si un ejercicio queda incompleto, integra sus avances y continúa.

## Ejercicio 1. Control de versiones (1 punto)
Inicializa un repositorio Git en la carpeta del proyecto proporcionado (incluye un `.gitignore`; revísalo y amplíalo si es necesario para .NET) y realiza un primer commit en `main` con el estado inicial. Desarrolla cada ejercicio de implementación (2, 3 y 4) en una rama independiente, utilizando nombres descriptivos con el prefijo `feature/`. Realiza al menos un commit por rama y fusiona cada rama con `main` antes de comenzar el siguiente ejercicio. Conserva las ramas y el historial.

## Ejercicio 2. Infraestructura (1 punto)
Configura mediante Docker Compose una instancia de SQL Server accesible desde el equipo anfitrión. Los datos deben conservarse al eliminar y volver a crear el contenedor mediante un volumen persistente con nombre.

## Ejercicio 3. Conexión (0,75 puntos)
Inicializa la base de datos con el script proporcionado (contiene `GO`: ejecútalo con `sqlcmd`, Azure Data Studio o una herramienta equivalente) y configura la cadena `DefaultConnection` en `appsettings.json` para que la aplicación se conecte correctamente.

## Ejercicio 4. Repositorio (6,25 puntos)
Crea la clase `Repositories/PedidoRepository.cs` que implemente `IPedidoRepository`:
- **Estructura (0,5):** la clase implementa la interfaz, recibe `IConfiguration` en el constructor para leer la cadena de conexión y está registrada en `Program.cs` para la inyección de dependencias.
- **GetAllAsync (0,5):** recupera todos los pedidos.
- **GetByIdAsync (1):** recupera un pedido por su identificador o devuelve null si no existe.
- **AddAsync (1,25):** almacena un nuevo pedido y devuelve el identificador generado.
- **UpdateAsync (1,25):** modifica un pedido existente. Devuelve `true` si se modificó una fila y `false` si no existe (el endpoint responde 204 o 404).
- **DeleteAsync (1):** borra un pedido. Devuelve `true` si se borró una fila y `false` si no existía (el endpoint responde 204 o 404).
- **GetByClienteAsync (0,75):** búsqueda parcial por cliente (`LIKE`) parametrizada, expuesta como `GET /api/pedidos?cliente=...`. Demuestra en las evidencias que al buscar con el valor `' OR 1=1 --` en el parámetro `cliente` no se devuelve toda la tabla.

## Ejercicio 5. Comprobaciones (1 punto)
Aporta evidencias del contenedor en ejecución (0,25) y de las seis operaciones de la API (0,125 cada una). Puedes utilizar Swagger, Postman o una herramienta equivalente. Guarda un fichero por evidencia en la carpeta `evidencias/` con estos nombres: `01-docker-ps`, `02-get`, `03-get-id`, `04-post`, `05-put`, `06-delete`, `07-get-cliente`.

## Entrega
Entrega un único ZIP en Classroom con el proyecto completo, **incluida la carpeta `.git` y el archivo `.gitignore`**, el archivo Docker Compose, el script SQL y la carpeta `evidencias`. No incluyas `bin` ni `obj`. Los cambios deben estar integrados en `main`. El proyecto debe compilar y arrancar con `dotnet run`.
