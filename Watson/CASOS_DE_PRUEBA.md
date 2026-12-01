# Pruebas propuestas: recomendaciones y Watson

| ID | Prueba | Resultado esperado |
|---|---|---|
| W01 | Abrir `/Asistente` sin IDs IBM | Formulario funcional; no intenta cargar IBM |
| W02 | Elegir género «Terror», alquiler y S/ 15 | Devuelve solo libros de Terror con alquiler <= 15 y stock > 0 |
| W03 | Elegir presupuesto S/ 0 para compra | No devuelve libros si todos los precios son mayores de 0 |
| W04 | Elegir interés «Stephen King» | Solo títulos/autores/descripciones que contengan ese término |
| W05 | Cambiar un libro a stock 0 | No aparece entre recomendaciones (sí podría aparecer en búsqueda informativa) |
| W06 | Invocar `/api/watson/catalogo/libros` sin token | HTTP 401 |
| W07 | Invocar la API con token inválido | HTTP 401 |
| W08 | Invocar `/api/watson/catalogo/recomendar` con token correcto | JSON contiene recomendaciones, precios, stock, enlaces |
| W09 | Configurar IDs de chat IBM y abrir la web | Widget de IBM visible |
| W10 | En Watson preguntar por un libro real | El chatbot llama `consultarLibros` y ofrece datos actuales |
| W11 | En Watson pedir recomendación con género, tipo y presupuesto | Watson recopila elecciones y llama `recomendarLibros` |
| W12 | Preguntar por plazo de alquiler | Watson usa `consultarPoliticas` y responde «30 días» |
| W13 | Apagar la API temporalmente | Watson ofrece recuperación, no inventa precio/stock |
| W14 | Configurar API token con 10 caracteres | La API responde 401 (token mínimo 32) |

**Estado:** lista de pruebas pendientes. No representan resultados obtenidos ni validación de producción.
