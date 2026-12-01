# Flujos de Watson que deben configurarse en IBM

**Este archivo es una guía de configuración, no es el JSON de un Skill exportado desde IBM.** El JSON del Skill / las acciones se obtiene desde la propia consola después de crearlas.

## Acción 1: «Recomiéndame un libro»
Frases de activación: «recomiéndame un libro», «no sé qué leer», «quiero algo de terror», «recomienda por presupuesto».

1. Watson dice: «¿Qué género te interesa?» El cliente contesta en lenguaje natural, por ejemplo «Terror». Se guarda en `categoria`. Opcionalmente llama a `listarCategorias` para mostrar opciones válidas.
2. Watson dice: «¿Quieres comprar o alquilar?» Guardar `tipo` como **`compra` o `alquiler`**.
3. Watson dice: «¿Tienes un presupuesto máximo en soles?» Guardar `presupuesto` numérico, opcional.
4. Watson dice: «¿Buscas algún autor, libro o tema especial?» Guardar texto `interes`, opcional.
5. Llama a `recomendarLibros` con `categoria` (opcional, texto), `tipo`, `presupuesto` (opcional), `interes` (opcional), `limite=3`. También es posible usar `categoriaId` numérico, pero no hace falta para una conversación sencilla.
6. **Si la extensión terminó correctamente**, mostrar la respuesta `body.mensaje` que devuelve la API. La sintaxis exacta de la variable depende de cómo Watson la mapee en el editor de acciones.
7. Si `body.cantidad = 0`, invitar a cambiar presupuesto o género. Si ocurre un error, indicar que el catálogo no está disponible, **sin inventar libros ni precios**.

## Acción 2: «Buscar un libro»
Frases: «¿Tienen Drácula?», «Busco a Stephen King», «¿Hay libros sobre programación?».

1. Preguntar título, autor o tema (`texto`).
2. Invocar `consultarLibros` con `texto`, `limite=5`, `disponibles=false`.
3. Mostrar `body.mensaje`, que contiene títulos, precios, stock y enlaces actuales.
4. Si no encuentra coincidencias, decirlo sin suponer disponibilidad.

## Acción 3: «Disponibilidad de un título»
Frases: «¿Puedo alquilar Harry Potter?», «¿Está disponible Dune para comprar?», «¿Hay ejemplares de It?».

1. Confirmar el título (`titulo`) si el lector no lo indicó.
2. Invocar `consultarDisponibilidad` con ese título cada vez que se pregunte por su disponibilidad.
3. Mostrar `body.mensaje`. Si hay varios resultados, pedir al lector que confirme el título y el autor. Si está agotado, el enlace de la respuesta lleva a la ficha donde puede pedir un aviso.
4. Si se solicita el precio, usar `consultarLibros` con el título confirmado, el `tipo` indicado y `disponibles=false`. Si falla la extensión, indicar que no se pudo consultar el catálogo.

## Acción 4: «Reglas de alquiler y compra»
Frases: «¿Cómo compro un libro?», «¿Cómo alquilo?», «¿Cuántos días puedo alquilar?», «¿Puedo pagar en línea?».

1. Invocar `consultarPoliticas`.
2. Mostrar `body.mensaje` o responder según sus propiedades.
3. No afirmar datos que la API desconoce: **horario, dirección, promociones, envíos o método de pago en caja**.

## Manejo de conversación
- El chatbot **no realiza compras ni alquileres**: enlaza a la página del libro para que el usuario confirme la operación después de iniciar sesión.
- Evitar pedir DNI, contraseñas, números de tarjeta y datos privados.
- Al fallar una extensión, ofrecer enlace al catálogo y la pantalla de recomendaciones guiadas.
- No almacenar conversaciones en la base de datos de la librería para el MVP.
- Al terminar de configurar las acciones, usar el menú **Upload/Download** de IBM para exportar el archivo JSON de acciones solicitado por Cibertec.
