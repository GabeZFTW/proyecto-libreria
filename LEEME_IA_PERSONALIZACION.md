# Librería Fantasías — recomendaciones inteligentes y sinopsis sin spoilers

## Qué se añadió

Esta entrega parte de `Proyecto_Libreria_IBM_Watson_2026.rar` (versión más reciente que compartiste), para conservar **perfil, compras/alquileres, deseos, reseñas, avisos, estadísticas y la API de Watson**.

- **Invitación de bienvenida**: aparece en Inicio una vez por sesión del navegador. Invita a elegir géneros y obras favoritas. Se puede cerrar o desactivar con «No volver a mostrar» en ese navegador.
- **Preferencias del lector**: en `/Asistente` puedes marcar varios géneros y obras. Las selecciones son privadas y están asociadas a la cuenta iniciada.
- **Patrones de compra y alquiler**: si el lector marca *Permito utilizar mi historial*, el sistema calcula afinidad por categorías y autores presentes en las transacciones registradas. Las compras tienen más peso que los alquileres.
- **Sugerencias explicables**: recomienda títulos reales disponibles que todavía no estén entre los favoritos, deseos o transacciones del usuario; explica de forma breve el motivo. No inventa libros.
- **Sinopsis ampliadas**: se prepararon 36 textos originales para los 36 títulos del SQL inicial, sin desenlaces ni grandes giros argumentales.

**Precisión técnica:** el recomendador implementado es un **motor basado en contenido y puntuaciones heurísticas**; no es un modelo de lenguaje entrenado ni aprendizaje automático. La integración existente con IBM Watson para chat y consultas públicas se conserva, pero IBM no recibe el historial privado de compras.

## Instalación en Visual Studio / MySQL

1. Extrae el ZIP en una carpeta nueva; **conserva una copia del proyecto anterior**.
2. Respalda `LibreriaDb` usando MySQL Workbench (`Server > Data Export`) antes de migrar.
3. Conéctate a `LibreriaDb` y ejecuta **solo** `Migraciones/003_preferencias_personales.sql`. Crea la tabla nueva `PreferenciasLectura` sin eliminar datos anteriores. Las migraciones 001 y 002 deben estar aplicadas si usas las funciones del lector de esta misma versión.
4. Revisa los textos y ejecuta `Migraciones/004_sinopsis_ampliadas_sin_spoilers.sql` si deseas aplicarlos. **No se aplican automáticamente.** Solo modifica filas con una descripción de menos de 260 caracteres, preservando descripciones largas que ya hubieras editado.
5. Abre `ProyectoLibreria.slnx` en Visual Studio con SDK .NET 10. Restaura paquetes y configura la conexión en **Administrar secretos de usuario** (`ProyectoLibreria` > clic derecho):

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=LibreriaDb;User=TU_USUARIO;Password=TU_CLAVE;"
     }
   }
   ```

   El archivo `appsettings.json` incluido NO contiene ninguna contraseña. Debes introducir la tuya **solo localmente**.
6. Ejecuta con F5. Inicia sesión con un usuario lector y entra en `/Asistente`. Marca 1 o 2 géneros y un par de obras. Guarda. Prueba Inicio y comprueba «Para ti, según tus gustos».
7. Si deseas que reconozca patrones de compra, marca voluntariamente *Permito utilizar mi historial de compras y alquileres*. En caso contrario, el motor usa gustos elegidos y lista de deseos, pero **no lee transacciones**.
8. En el detalle de un libro, comprueba la etiqueta **Sinopsis sin spoilers**. Las descripciones cambian cuando ejecutas el SQL editorial del paso 4.

**Nunca ejecutes** `Libreriadb_instalacion_desde_cero_NO_EJECUTAR_EN_BD_ACTUAL.sql` sobre tu base existente: contiene `DROP DATABASE` y borraría datos.

## Cómo recomienda

El algoritmo asigna puntuaciones a libros del catálogo según:

- Géneros seleccionados explícitamente: +20.
- Coincidencia de género con obras favoritas: +12.
- Mismo autor que una obra favorita: +15.
- Géneros de obras incluidas en deseos: +6.
- Si se autoriza el historial: compras +4 por transacción de la misma categoría, alquileres +2; autores conocidos aportan +8.

Los libros agotados, ya elegidos, guardados o ya adquiridos (cuando el historial está autorizado) no aparecen como novedades. Todos los resultados llevan explicación de afinidad y abren la ficha del libro.

Este mecanismo es **determinista** y adecuado para la demostración académica. Para un modelo predictivo entrenado con datos (p. ej. ML.NET), se necesitarían suficientes transacciones reales y evaluación del modelo; no se afirma esa capacidad en esta entrega.

## Ejemplo para mostrar al profesor

- Inicia sesión como lector de prueba.
- Entra en `/Asistente` y elige **Fantasía** y **El Hobbit**.
- Guarda. Aparecerán otras obras de fantasía existentes en la BD, con explicación como «elegiste Fantasía».
- Entra a Inicio y comprueba el módulo «Para ti, según tus gustos».
- Si hay transacciones previas y se permite el historial, activa la casilla y comprueba cómo varían las propuestas.
- Abre un libro y muestra su sinopsis ampliada (tras ejecutar la migración 004).

## Límites y seguridad

- Las recomendaciones se calculan localmente; **no se envían compras a Watson** ni a terceros.
- El consentimiento de historial se puede desmarcar al editar las preferencias. Los resultados cambian en la siguiente consulta.
- Las preferencia se guardan en tu base de datos. La opción «No volver a mostrar» del aviso se guarda únicamente en el navegador del visitante.
- Para uso comercial harían falta una política de privacidad y revisión editorial, y ampliar pruebas de seguridad, rendimiento y calidad.
- Esta entrega **no fusiona el módulo simulado de pagos** del ZIP anterior porque el RAR más reciente suministrado no lo contenía. No se ha eliminado de ese otro proyecto; conserva ambas versiones hasta que se decida unificar sus cambios.
- No se ha verificado compilación ni ejecución real contra MySQL desde este entorno (SDK .NET y servidor MySQL no instalados). Sigue `PRUEBAS_IA.md` para comprobarla en tu computadora.
