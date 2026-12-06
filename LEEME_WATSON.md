# Proyecto Librería con integración preparada para IBM watsonx Assistant

Este proyecto parte de `Proyecto_Libreria_Mejorado_2026.zip` y conserva el sistema ASP.NET Core MVC + MySQL existente.

## Qué incluye

- Pantalla funcional **/Asistente**: recomendaciones por género, operación, presupuesto e interés. La ficha enlaza a otros títulos del mismo género. Si una consulta queda vacía, el lector puede quitar un filtro y conservar los demás.
- Panel **Asistente** con búsqueda del catálogo, recomendaciones y guía de compra o alquiler. Al configurar IBM, también aparece **Abrir chat**.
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
3. Ejecutar `Migraciones/001_funciones_lector.sql` y luego `Migraciones/002_vistas_libros.sql` en la misma base. La segunda migración habilita las visitas de las fichas y las estadísticas.
4. Ejecutar la web y probar `/Asistente`.
5. Seguir `Watson/CONFIGURACION_PASO_A_PASO.md` para activar IBM con variables de entorno y vincular su extensión.

**Nunca ejecutes `Libreriadb_instalacion_desde_cero_NO_EJECUTAR_EN_BD_ACTUAL.sql` sobre tu BD existente.** El script contiene `DROP DATABASE`.
