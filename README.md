# Proyecto Libreria

Prototipo academico de una libreria web para consultar libros, registrar compras y alquileres, generar recibos y administrar devoluciones. Esta entrega inicial permite continuar el desarrollo en equipo; no representa una version de produccion validada.

## Estado actual

El codigo incluye catalogo con busqueda y categorias, cuentas con roles Cliente y Admin, mantenimiento de libros, operaciones de compra o alquiler, recibos PDF y devoluciones con reposicion de stock.

Watson Assistant todavia no esta integrado. El requisito academico es un chatbot o asistente virtual con Watson Assistant y su exportacion JSON. Chatwoot es otro producto y no forma parte de esta version.

Existen correcciones y pruebas pendientes. Los resultados de compilacion originales no se incluyen; la compilacion y la ejecucion deben comprobarse en un entorno con las dependencias instaladas.

## Tecnologias

- C# y ASP.NET Core MVC sobre .NET 10.
- Razor, Bootstrap, JavaScript y jQuery.
- MySQL con Entity Framework Core y Pomelo 9.0.0.
- BCrypt.Net-Next para hashes de contrasenas.
- iTextSharp.LGPLv2.Core para generar PDF.

Las versiones de paquetes estan declaradas en `src/ProyectoLibreria/ProyectoLibreria.csproj`.

## Organizacion

```text
src/
  ProyectoLibreria.slnx
  ProyectoLibreria/
    Controllers/
    Models/
    Properties/
    Views/
    wwwroot/
    Program.cs
    ProyectoLibreria.csproj
database/
  Libreriadb.sql
docs/
  Informe_de_Proyecto_Libreria.docx
  academico/
```

Los PDF academicos y el informe se conservan como materiales del equipo. El informe contiene secciones pendientes de completar.

## Requisitos para ejecutar

1. SDK de .NET 10. Instalar solo un editor no instala necesariamente el SDK.
2. Una instancia de MySQL accesible desde el equipo donde se ejecuta la aplicacion.
3. Una herramienta para ejecutar SQL, como MySQL Workbench o el cliente de MySQL.
4. Conexion a internet para restaurar paquetes NuGet y cargar recursos externos de interfaz.

Se puede utilizar Visual Studio, Visual Studio Code u otro editor. No es necesario tener Visual Studio Code para compartir el repositorio.

## Preparar la base de datos

Ejecuta `database/Libreriadb.sql` unicamente contra una instancia de desarrollo destinada a este proyecto.

**El script elimina la base `LibreriaDb` si existe y la crea de nuevo. No lo ejecutes sobre datos que quieras conservar.**

El script crea las tablas Categorias, Libros, Usuarios y Transacciones, y carga 36 libros y 13 categorias. No crea una cuenta administradora compartida.

Prepara una cuenta de MySQL con los permisos que necesite la aplicacion sobre `LibreriaDb`. Cada integrante debe utilizar sus propias credenciales locales.

## Configurar la conexion y ejecutar

Abre PowerShell en la raiz de este repositorio. Sustituye los valores de ejemplo por los de tu entorno:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=localhost;Database=LibreriaDb;User=TU_USUARIO_LOCAL;Password=TU_CLAVE_LOCAL;'
dotnet restore src/ProyectoLibreria.slnx
dotnet run --project src/ProyectoLibreria/ProyectoLibreria.csproj --launch-profile http
```

La variable se aplica a esa sesion de PowerShell. No guardes tu clave en archivos versionados. La conexion de `appsettings.json` esta vacia deliberadamente y debe proporcionarse antes de iniciar: el programa detecta la version de MySQL durante la configuracion.

El perfil HTTP declara `http://localhost:5207`. El perfil HTTPS declara `https://localhost:7170` y requiere el certificado de desarrollo correspondiente. Consulta tambien las direcciones que muestra la consola.

## Preparar una cuenta administradora de prueba

1. Inicia la aplicacion y registra una cuenta mediante el formulario de registro. Se crea con rol Cliente y la contrasena se guarda como hash BCrypt.
2. Desde una herramienta administrativa de MySQL, consulta el identificador de esa cuenta:

```sql
SELECT Id, Nombre, Email, Rol FROM Usuarios;
```

3. En tu base local, utiliza el Id verificado de tu cuenta para asignarle el rol Admin:

```sql
-- Sustituye 123 por el Id verificado de tu cuenta local.
UPDATE Usuarios SET Rol = 'Admin' WHERE Id = 123;
```

4. Cierra la sesion web y vuelve a iniciarla para actualizar el rol de la identidad.

No insertes contrasenas en texto plano en la tabla Usuarios ni distribuyas una cuenta administradora comun.

## Trabajo en equipo

Mantener `main` como version compartida. Crear una rama por tarea, realizar cambios pequenos y abrir una pull request para revision antes de integrar.

Ejemplos de ramas: `feature/watson`, `fix/operaciones`, `docs/scrum` y `test/integracion`. Los nombres son sugerencias; no representan tareas ya realizadas.

Registrar cada tarea con responsable y criterios de aceptacion. El curso solicita seguimiento con Trello; el repositorio y las pull requests pueden complementar esas evidencias.

Para documentos Word, acordar un responsable de consolidacion para evitar ediciones simultaneas del mismo archivo. No subir copias ZIP/RAR ni carpetas bin, obj o .vs.

## Pendientes prioritarios

1. Asociar las transacciones con el usuario autenticado.
2. Autorizar el acceso a recibos y PDF segun el propietario o personal permitido.
3. Resolver colisiones de numeros de recibo y concurrencia del stock.
4. Procesar la nueva URL de portada en el formulario de edicion.
5. Completar validaciones, proteccion antifalsificacion y manejo de errores.
6. Integrar Watson Assistant, probarlo y conservar la exportacion JSON exigida.
7. Ejecutar pruebas funcionales, unitarias e integracion y registrar resultados.
8. Completar Scrum, viabilidad, riesgos, manuales, referencias e informe final.

El recibo es interno. La aplicacion no verifica pagos ni emite comprobantes electronicos de SUNAT. La pagina de privacidad y algunos datos de interfaz requieren revision.

## Alcance de esta publicacion inicial

Se organizo una copia del codigo existente y de la documentacion. Se retiraron de esta copia las credenciales locales de conexion y la cuenta administradora incluida en el SQL original. No se implementaron funcionalidades nuevas ni se completaron pruebas academicas.

Las bibliotecas de terceros conservan los avisos y licencias que se distribuyen en `wwwroot/lib`. Las portadas y documentos mantienen sus derechos y autoria correspondientes; su inclusion no concede una licencia general de redistribucion.
