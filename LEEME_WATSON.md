# Proyecto Librería con integración preparada para IBM watsonx Assistant

Este proyecto parte de `Proyecto_Libreria_Mejorado_2026.zip` y conserva el sistema ASP.NET Core MVC + MySQL existente.

## Qué incluye

- Pantalla funcional **/Asistente**: recomendaciones guiadas por género, tipo de operación, presupuesto e interés; consulta MySQL, filtra por stock y ordena por precio.
- Botón **Ayuda** con chat de IBM cuando se configura una instancia. Si el servicio no está disponible, el botón abre la guía de compra y alquiler, con acceso a la búsqueda del catálogo.
- API REST de solo lectura protegida: `/api/watson/catalogo/{categorias,libros,recomendar,disponibilidad,politicas}`. Las consultas de disponibilidad leen MySQL en cada solicitud.
- **Mi perfil** con historial, deseos y avisos de disponibilidad. Las fichas muestran las reseñas y el promedio de estrellas.
- Archivo OpenAPI JSON y guía para crear las cuatro acciones en IBM.
- Lista de pruebas pendientes para sustentar la integración.

## Qué NO está terminado

No se ha creado un asistente en tu cuenta de IBM ni configurado una extensión en IBM, porque este paquete **no tiene acceso a esa cuenta**, sus identificadores, la clave compartida ni un dominio HTTPS público.
Por lo tanto, el chat no está conectado en vivo hasta completar `Watson/CONFIGURACION_PASO_A_PASO.md`.

Los resultados de `/Asistente` se calculan en ASP.NET Core usando filtros explícitos: no es un motor de IA generativa, sino la parte de recomendaciones del sistema que Watson puede consultar.

## Comienzo rápido

1. Abrir `ProyectoLibreria.slnx`.
2. Mantener la conexión MySQL configurada por User Secrets del proyecto anterior.
3. Ejecutar `Migraciones/001_funciones_lector.sql` en la base existente para habilitar las nuevas funciones del lector.
4. Ejecutar la web y probar `/Asistente`.
5. Seguir `Watson/CONFIGURACION_PASO_A_PASO.md` para activar IBM con variables de entorno y vincular su extensión.

**Nunca ejecutes `Libreriadb_instalacion_desde_cero_NO_EJECUTAR_EN_BD_ACTUAL.sql` sobre tu BD existente.** El script contiene `DROP DATABASE`.
