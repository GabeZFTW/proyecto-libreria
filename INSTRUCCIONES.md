# Proyecto Librería — versión mejorada 2026

Este paquete contiene el código fuente y las portadas del proyecto de librería original, con correcciones de seguridad y consistencia de inventario. **No incluye el directorio `.vs`, `bin` ni `obj`**; Visual Studio los vuelve a generar. No incluye contraseñas.

## 1. Respalda tus datos ANTES de usarlo

1. Haz una copia completa de la carpeta original (RAR o ZIP).
2. Exporta tu base de datos **LibreriaDb** desde MySQL Workbench (Data Export) o con `mysqldump`.
3. **NO ejecutes** `Libreriadb_instalacion_desde_cero_NO_EJECUTAR_EN_BD_ACTUAL.sql` contra la BD que ya utilizas: ese archivo antiguo contiene `DROP DATABASE IF EXISTS LibreriaDb;` y eliminaría todo.
4. Abrir la base existente en MySQL Workbench y ejecutar [Migraciones/001_funciones_lector.sql](Migraciones/001_funciones_lector.sql). Es un cambio aditivo: crea las tablas de reseñas, deseos y avisos, preservando las transacciones. Los recibos anteriores sin usuario asignado (`NULL`) solo podrán ser consultados por un administrador.
5. Ejecutar [Migraciones/002_vistas_libros.sql](Migraciones/002_vistas_libros.sql) en la misma base para registrar las visitas a las fichas. El panel administrador combina este conteo nuevo con las compras y listas de deseos existentes.
6. Ejecutar [Migraciones/003_preferencias_personales.sql](Migraciones/003_preferencias_personales.sql) antes de iniciar sesión. Esta migración crea la tabla que usan Inicio y Asistente para las recomendaciones de cada lector.

## 2. Abrir el proyecto en la computadora del equipo

1. Para demostrar la T2, abre la rama principal (`main`) del repositorio. Si descargaste su ZIP, descomprímelo y abre la carpeta que contiene `ProyectoLibreria.slnx`.
2. Abre `ProyectoLibreria.slnx` con Visual Studio compatible con .NET 10, o abre `ProyectoLibreria/ProyectoLibreria.csproj`.
3. Comprueba que tienes instalados .NET SDK 10 y MySQL Server, y que puedes conectarte a la base `LibreriaDb`. Si partes de una instalación vacía, usa el script inicial únicamente en una instancia de prueba sin una base `LibreriaDb` que quieras conservar.
4. Ejecuta **Restaurar paquetes NuGet**. Desde la terminal también puedes comprobar la compilación con `dotnet build ProyectoLibreria.slnx -c Release`.
5. En MySQL Workbench selecciona LibreriaDb y aplica en orden las migraciones pendientes de la carpeta Migraciones. Son necesarias 001, 002, 003 y 005. La 004 amplía las sinopsis cortas y es opcional. La 005 crea la tabla PerfilLecturaLibros para el chat y las recomendaciones. Revisa los datos de ejemplo antes de aplicarla si ya personalizaste las pistas.

## 3. Configurar MySQL (NUEVO, OBLIGATORIO)

La contraseña que estaba guardada en `appsettings.json` **fue retirada**. Es intencional. Introduce una nueva configuración personal para tu PC:

**Opción Visual Studio:** clic derecho en el proyecto `ProyectoLibreria` → **Administrar secretos de usuario**. Pega un JSON como este y sustituye los valores:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LibreriaDb;User=TU_USUARIO;Password=TU_CLAVE;"
  }
}
```

**Opción consola:** dentro de la carpeta que contiene `ProyectoLibreria.csproj`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=LibreriaDb;User=TU_USUARIO;Password=TU_CLAVE;"
```

Los secretos se guardan fuera de la carpeta del proyecto. Si tu conexión original tenía ajustes especiales (puerto, SSL, etc.), inclúyelos también. Considera **cambiar la contraseña de MySQL** si la carpeta original se compartió con otras personas.

> Importante: User Secrets se carga automáticamente en entorno `Development`. Para un servidor publicado configura la variable de entorno `ConnectionStrings__DefaultConnection` y despliega HTTPS.

### Configurar Google Gemini (opcional)

Desde la carpeta ProyectoLibreria, donde está el archivo .csproj, guarda tu propia clave en User Secrets para desarrollo:

```powershell
dotnet user-secrets set "Gemini:ApiKey" "TU_CLAVE_DE_GEMINI"
```

También puedes definir la variable de entorno Gemini__ApiKey. No guardes claves en el repositorio. Sin clave, Librero usa el catálogo y las respuestas locales. Para una instalación nueva sigue las instrucciones de este archivo en lugar de las guías históricas de Watson.

## 4. Ejecutar

Ejecuta con F5 desde Visual Studio o usa `dotnet run` desde `ProyectoLibreria/`. Comprueba estos módulos en este orden:

- Inicio y catálogo, portada de libros, filtros y detalles.
- Registro de un cliente nuevo e inicio de sesión.
- Compra o alquiler. Debe mostrarse el recibo y descontarse el stock **una sola vez**.
- En el menú, **Mi perfil**: verificar los datos de la cuenta y el historial, con las operaciones vinculadas al cliente que inició sesión.
- Guardar y quitar un libro de la lista de deseos. Publicar, editar y eliminar una reseña desde su ficha.
- Solicitar un aviso de compra o alquiler desde un libro agotado. Reponerlo desde el panel de administración o registrar una devolución. El aviso aparece en el perfil y se cuenta en el menú hasta marcarlo como leído. El catálogo usa los mismos ejemplares para ambas modalidades.
- Inicia sesión como administrador; prueba creación y edición de libros y registro de devoluciones.
- En **Panel Admin → Estadísticas**, comprueba las compras por libro y género, los títulos guardados en deseos y las fichas vistas de títulos sin compras. Las visitas cuentan desde esta actualización, incluyen aperturas repetidas de una ficha y excluyen las del administrador.
- Intenta abrir el enlace de un recibo de otro cliente; el servidor debe bloquearlo.
- El PDF descargado es un **comprobante interno académico**, no un comprobante oficial SUNAT.

Consulta `PRUEBAS_MANUALES.md` para la matriz detallada.

## 5. Compatibilidad y limitaciones

- Conservar `ASP.NET Core MVC / C# / .NET 10`, `MySQL` y la estructura general de carpetas.
- El historial consulta las transacciones por su usuario original. Los avisos se entregan dentro de la web cuando vuelve a haber ejemplares; desde el perfil se pueden cancelar los avisos todavía pendientes.
- Los registros históricos con `UsuarioId = NULL` **no se atribuyen automáticamente** a un usuario para evitar exponerlos a otra persona.
- Al editar un libro, la portada antigua se conserva si no se sube otra imagen ni se introduce una URL nueva.
- Las imágenes nuevas admiten JPG, PNG y WebP válidos de hasta 5 MB; las URL externas deben empezar por `https://`.
- No hay pagos en línea ni emisión de boletas SUNAT. No usar como comercio real sin seguridad adicional, respaldo, cumplimiento legal y pruebas en entorno de producción.
- El botón **Librero** ofrece Chat, Quiz y A ciegas. Prueba una consulta de disponibilidad por título y una recomendación abierta con Gemini.
