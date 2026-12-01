# Matriz de pruebas — por realizar en Windows + MySQL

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

Registrar por prueba: fecha, responsable, resultado (aprobado/fallido), captura, y observaciones. **Estas pruebas no han sido ejecutadas en el entorno actual.**
