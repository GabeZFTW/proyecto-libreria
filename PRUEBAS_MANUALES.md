# Matriz de pruebas de la librería

| Prueba | Pasos | Resultado esperado |
|---|---|---|
| P01 | Abrir Inicio, catálogo y ficha de un libro | Se muestran las portadas, títulos, categorías y precios |
| P02 | Registrar un usuario nuevo con correo válido | Se crea una cuenta Cliente (nunca Admin) |
| P03 | Registrar contraseña de 4 caracteres | Aparece mensaje de validación; no se crea cuenta |
| P04 | Iniciar sesión de un usuario; registrar una compra | Aparece recibo y stock disminuye una unidad |
| P05 | Registrar un alquiler | Stock -1; estado Pendiente; vencimiento 30 días después |
| P06 | Abrir Mis operaciones | Solo muestra las compras y alquileres del usuario autenticado |
| P07 | Copiar el URL de recibo de usuario A y abrirlo con usuario B | Respuesta 403/Acceso denegado; no se muestran datos de A |
| P08 | Repetir P07 con la ruta DescargarReciboPdf | Respuesta 403/Acceso denegado |
| P09 | Cerrar sesión y abrir un recibo | Redirección a la pantalla de inicio de sesión |
| P10 | Intentar comprar cuando el stock está en cero | No crea transacción ni resta stock; informa agotado |
| P11 | Abrir dos sesiones y comprar el último ejemplar al mismo tiempo | Solo una operación es registrada; el stock no queda negativo |
| P12 | Administrador marca una renta como Devuelto | Estado Devuelto y stock +1 |
| P13 | Repetir inmediatamente la devolución con el mismo ID | No vuelve a aumentar el stock |
| P14 | Editar precio o stock a un valor negativo | Muestra un error y no guarda |
| P15 | Editar portada pegando una URL HTTPS | Se actualiza la imagen y permanece tras recargar |
| P16 | Editar sin cambiar portada | Se conserva la portada anterior |
| P17 | Subir un archivo que no sea una imagen válida o que supere 5 MB | El servidor lo rechaza |
| P18 | Intentar eliminar un libro con transacciones | No lo elimina; muestra aviso |
| P19 | Filtrar catálogo por categoría y por autor | Muestra los libros correctos |
| P20 | Registrar una operación y descargar PDF como propietario | Se genera PDF correcto con número de recibo único |
| P21 | Enviar POST de operación sin token antifalsificación | El servidor rechaza la operación (HTTP 400) |
| P22 | Comprobar que el proyecto abre con User Secrets configurado | Conexión a MySQL correcta sin guardar clave en appsettings.json |

Las pruebas ejecutadas para la T2 se registran a continuación. Los demás casos de la matriz siguen pendientes de una ejecución documentada.

## Verificación de T25 y T26 · 06/12/2026

Pruebas realizadas con la solución en configuración Release, .NET 10 y una base MySQL 8.4 de prueba cargada con el catálogo del repositorio. La compilación obtuvo 0 errores y 0 advertencias.

| Tarjeta | Responsable en Notion | Qué se puede probar |
|---|---|---|
| [T25 · HU22](https://app.notion.com/p/Integrar-el-asistente-en-la-p-gina-web-420abc8e810881babbf4fac794816df8) | Brayan Guevara Ruiz | Desde Asistente se puede buscar un libro, abrir la guía y entrar al recomendador. Queda pendiente probar el chat con la cuenta de IBM del grupo. |
| [T26 · HU23](https://app.notion.com/p/Implementar-recomendaciones-guiadas-del-cat-logo-42eabc8e81088083a74fdba65798fc2d) | Eduardo Gabriel Yaya Paco | Desde una ficha se pueden buscar otros libros del mismo género. Si no hay resultados, se puede quitar un filtro y dejar los demás. |

Ambas tareas apoyan el objetivo del sprint al facilitar que el lector encuentre un título disponible para comprar o alquilar.

| Caso | Precondición | Pasos | Resultado esperado | Resultado obtenido |
|---|---|---|---|---|
| T25 · Panel y búsqueda | Catálogo con «1984» | Abrir Asistente, buscar «1984» y abrir su ficha | El lector encuentra el título y puede acceder a la guía y al recomendador | El catálogo mostró «1984» de George Orwell. Al volver a abrir el panel, el campo conservó la búsqueda. La guía y el recomendador también abrieron. [Panel](Evidencias/T2/Evidencia_T25_Panel.jpg) |
| T26 · Libros similares | Ficha de «1984», género Distopía | Seleccionar «Recomiéndame libros similares» | Aparecen otros títulos del mismo género con stock | Apareció «Los Juegos del Hambre» a S/ 11.00 de alquiler. Al abrir el recomendador desde el catálogo filtrado, Distopía siguió seleccionada. |
| T26 · Ajuste del presupuesto | Recomendaciones de Distopía desde «1984» | Introducir S/ 10,50 y pulsar «Buscar sin límite de precio» | Se conserva el género, el alquiler y el libro de origen al quitar el presupuesto | La consulta inicial mostró cero resultados. Al quitar el límite apareció «Los Juegos del Hambre». [Antes](Evidencias/T2/Evidencia_T26_Recomendaciones.jpg) · [Después](Evidencias/T2/Evidencia_T26_Resultado.jpg) |
| T26 · Validación de filtros | Catálogo de prueba con existencias conocidas | Comparar 10,50 y 10.50, introducir valores inválidos y probar un libro con stock cero | Ambos formatos decimales equivalen. Se rechaza un presupuesto inválido y se excluyen libros agotados | Los filtros devolvieron el mismo precio con coma y punto. Los valores inválidos mostraron un mensaje y el agotado quedó fuera. |
| Regresión | Base de prueba con cuentas temporales | Registrar e iniciar sesión, guardar y quitar un deseo, comprar, alquilar, ver estadísticas y descargar el recibo | Se completan los flujos web con MySQL | Pasaron el registro y el rechazo de correo con espacios, las tres secciones del perfil, deseos, compra, alquiler a 30 días, estadísticas y descarga del PDF. |

Se repitió la prueba el 06/12 con un esquema MySQL recién creado y las dos migraciones aplicadas. T25 y T26 pasaron en ese entorno. Las rutas de perfil y estadísticas solicitaron iniciar sesión, y la API del catálogo respondió HTTP 401 sin configuración de acceso. La consulta de dependencias directas y transitivas a NuGet no reportó avisos de vulnerabilidad.
