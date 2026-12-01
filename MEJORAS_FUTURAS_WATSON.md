# Propuesta para integrar IBM Watson Assistant (pendiente)

**No se ha implementado un asistente de IA en el código actual**, pues faltan las credenciales y la configuración del servicio.

Propuesta de MVP académico:

1. Registrar el proyecto de IBM Watson Assistant y definir intenciones / acciones: consultar títulos, consultar disponibilidad, consultar precio de venta o alquiler y explicar condiciones de devolución.
2. Crear un **endpoint de solo lectura** en ASP.NET Core para consultar libros (por título/autor/categoría), con límites de resultados y sin datos privados.
3. Conectar el flujo de Watson Assistant al endpoint mediante integración segura según el producto/plan disponible, de modo que responda con **stock real de la base MySQL**, no respuestas inventadas.
4. Mantener la API key/credenciales **solo en servidor** (User Secrets/variables de entorno), nunca en `wwwroot` ni JavaScript público.
5. Mostrar el widget del asistente web solo cuando el servicio esté funcionando y se hayan validado las respuestas.
6. Exportar el recurso JSON que exija el docente y preparar pruebas verificables.

**No conectarlo directamente a la BD ni darle permisos para cambiar inventario o ver datos personales** durante la primera versión. Primero un prototipo que consulte catálogo público.
