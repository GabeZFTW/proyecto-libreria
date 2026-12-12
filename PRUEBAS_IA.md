# Pruebas manuales — personalización literaria

| ID | Precondición y acción | Resultado esperado | Resultado real / evidencia |
| --- | --- | --- | --- |
| IA01 | Lector inicia sesión y abre Inicio por primera vez en la sesión | Aviso con «Recuerda nuestra función de recomendación» y enlace | Pendiente: adjuntar captura |
| IA02 | Cerrar aviso y recargar Inicio | No aparece otra vez en esa sesión | Pendiente |
| IA03 | Abrir Inicio, pulsar «No volver a mostrar» y abrir otra sesión | El aviso permanece oculto en ese navegador | Pendiente |
| IA04 | Lector marca «Fantasía» y «El Hobbit», guarda | Preferencias persistidas; en `/Asistente` aparecen recomendaciones existentes y con stock | Pendiente |
| IA05 | Lector desmarca «Permito utilizar mi historial...» | No se consultan transacciones para recomendaciones personalizadas | Pendiente: revisar respuesta con usuario de prueba |
| IA06 | Lector con compras de terror autoriza historial | Mejora posición de títulos del género comprados sin incluir títulos ya comprados | Pendiente |
| IA07 | Un segundo usuario ingresa a su cuenta | No ve ni modifica gustos del primero | Pendiente |
| IA08 | Usar un usuario nuevo sin preferencias | No ve historial ajeno; invitación a elegir obras | Pendiente |
| IA09 | Aplicar migración `004_sinopsis...sql` sobre BD de prueba | Se amplían sinopsis cortas; no se actualizan las largas de >260 caracteres | Pendiente |
| IA10 | Abrir ficha `1984` y `El Hobbit` tras migración | Sinopsis más amplia, sin final ni giro revelado | Pendiente |
| IA11 | Probar compras/alquileres, perfil, lista deseos y Watson existentes | Funcionan sin regresiones | Pendiente |

**No marcar «Aprobado» sin ejecutar la prueba.** Guardar capturas del navegador y de las consultas SQL con fecha para el Sprint Review de Cibertec.
