# Análisis técnico y correcciones realizadas

| ID | Problema comprobado en el código antiguo | Corrección en esta copia | Nivel |
|---|---|---|---|
| E01 | `LibrosController.Recibo` y `DescargarReciboPdf` no tenían autorización ni comprobaban el propietario | `[Authorize]` más verificación de `UsuarioId` o rol Admin | Crítico |
| E02 | `ProcesarOperacion` no asignaba `UsuarioId` | Se lee el ID de la identidad autenticada y se guarda en `Transaccion.UsuarioId` | Alto |
| E03 | El stock se decrementaba en memoria con lectura seguida de escritura | `ExecuteUpdateAsync` condicionado `Stock > 0`, dentro de una transacción SQL | Alto |
| E04 | Una devolución doble o simultánea podía sumar stock dos veces | Actualización condicional de la renta y reposición atómica dentro de una transacción | Alto |
| E05 | Contraseña MySQL presente en `appsettings.json` | Se elimina y se configura por User Secrets/variable de entorno | Alto |
| E06 | Los recibos usaban una marca de tiempo de un segundo como identificador | Identificador aleatorio de 20 caracteres compatible con la columna UNIQUE | Medio |
| E07 | `Admin/Editar.cshtml` enviaba `nuevaUrl` pero el controlador lo ignoraba | La nueva URL se procesa y conserva la imagen anterior si no hay reemplazo | Medio |
| E08 | No había validación suficiente de precios, stock o tamaño de imagen | `DataAnnotations`, validación de URL, cabecera real y tamaño máximo de imagen | Medio |
| E09 | Eliminación de un libro referenciado en transacciones provocaba error de clave foránea | Se bloquea la eliminación con explicación al usuario | Medio |
| E10 | No todas las acciones POST usaban antifalsificación declarada | Filtro global `AutoValidateAntiforgeryTokenAttribute` y atributos explícitos | Medio |
| E11 | No existía un historial de operaciones para el cliente | Nueva pantalla **Mis operaciones** con los recibos del usuario | Mejora |
| E12 | Catálogo de Libros tenía filtro por categoría, sin búsqueda de texto | Búsqueda por título o autor, combinable con categoría | Mejora |

## Mejoras sugeridas, todavía NO realizadas

1. Integración real de **IBM Watson Assistant** con API de catálogo de solo lectura y credenciales en servidor.
2. Autenticación con ASP.NET Core Identity (bloqueo por intentos, recuperación de contraseña, confirmación de correo y gestión de sesiones).
3. Control de privacidad y consentimiento, datos personales, registro de auditoría y política de conservación de datos.
4. Pruebas automatizadas de rutas, autorización, inventario concurrente y devoluciones con una base de datos de pruebas MySQL.
5. Reportes administrativos de libros más alquilados, ventas por periodo y stock bajo.
6. Control de stock por **ejemplar físico** en lugar de únicamente un contador por título, si la librería maneja ediciones y condiciones diferentes.
7. Despliegue HTTPS con logging centralizado, backups automáticos y monitorización.

## Advertencias

La corrección del código **no equivale a pruebas exitosas de ejecución**. Antes de un despliegue en tu PC, revisar las pruebas de `PRUEBAS_MANUALES.md`. No sobrescribir la base de datos de producción ni correr el SQL de instalación destructiva.
