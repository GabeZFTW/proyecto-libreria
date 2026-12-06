# IBM watsonx Assistant en Proyecto Librería — configuración real

## Estado de la integración

- **Implementado en la web:** consultas de libros, disponibilidad actual, recomendaciones y condiciones de compra y alquiler mediante una API de lectura protegida. El panel «Asistente» ofrece búsqueda, recomendaciones y la guía de compra y alquiler. «Abrir chat» aparece cuando se configura IBM.
- **Pendiente de configuración en TU cuenta IBM:** crear/vincular el asistente, añadir la extensión, diseñar las acciones y conseguir los tres identificadores públicos del chat.
- **No hay una API key IBM embebida en el código.** La extensión usa su propio token privado para consultar tu API.

## Paso 1. Ejecutar el proyecto y probar las recomendaciones locales

1. Abrir `ProyectoLibreria.slnx` en Visual Studio 2022 compatible con .NET 10 (o la versión que admita el SDK 10).
2. Mantener la conexión MySQL existente mediante **User Secrets** o `ConnectionStrings__DefaultConnection`. Ejecutar `Migraciones/001_funciones_lector.sql` y después `Migraciones/002_vistas_libros.sql` en la base existente antes de iniciar.
3. Ejecutar el proyecto y abrir `/Asistente`. Selecciona género, operación, presupuesto y tema. Deben aparecer libros disponibles de tu base actual.
4. No es necesario usar IBM para probar ese recomendador: funciona localmente y permite comprobar primero que las consultas son correctas.

## Paso 2. Crear IBM watsonx Assistant

1. Entrar a IBM Cloud y crear/abrir el asistente en **watsonx Assistant** (según el producto habilitado en tu cuenta).
2. En **Integrations → Web chat → Open**, seleccionar el entorno **Draft** o **Live** y pulsar **Confirm → Embed** para ver el código.
3. Copiar **integrationID**, **region** y **serviceInstanceID** de ese código.
4. Abrir una terminal en la carpeta `ProyectoLibreria` que contiene el archivo `ProyectoLibreria.csproj` y definir las variables para el proceso de la web:

```powershell
$env:WatsonAssistant__IntegrationId = "TU_INTEGRATION_ID"
$env:WatsonAssistant__Region = "TU_REGION"
$env:WatsonAssistant__ServiceInstanceId = "TU_SERVICE_INSTANCE_ID"
```

5. Si el código de IBM incluye `subscriptionID`, configurar también `WatsonAssistant__SubscriptionId`. Para elegir la versión del widget, se puede definir `WatsonAssistant__ClientVersion`.
6. Después de configurar el token y el dominio en el paso siguiente, ejecutar `dotnet run` desde la misma terminal. En un servidor o Visual Studio, configurar las variables en el entorno que inicia el proceso. Abrir la web y pulsar **Asistente → Abrir chat** para cargar el chat oficial.

> Los tres ID anteriores son identificadores destinados al navegador. **No introduzcas la IBM API key en JavaScript o en el HTML.**

## Paso 3. Permitir que Watson consulte la base de datos real

**Importante:** IBM es un servicio en la nube y **no puede llamar a `https://localhost` de tu PC**. Para usar la extensión, la aplicación deberá estar accesible desde IBM mediante una URL HTTPS pública válida. Para pruebas, se puede configurar un túnel seguro autorizado; para producción, conviene un servidor con HTTPS y seguridad apropiada. No publiques el panel administrativo ni MySQL directamente a internet.

1. Generar un token aleatorio de al menos 32 caracteres. En PowerShell:

```powershell
$bytes = New-Object byte[] 32
$generador = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$generador.GetBytes($bytes)
$generador.Dispose()
$token = [BitConverter]::ToString($bytes).Replace('-', '')
$env:WatsonAssistant__CatalogApiToken = $token
```

2. Configurar el dominio HTTPS de la aplicación para generar enlaces que el lector pueda abrir:

```powershell
$env:WatsonAssistant__PublicBaseUrl = "https://TU-DOMINIO-HTTPS"
```

3. Abrir `Watson/extension-catalogo-openapi.json` y **cambiar** `https://TU-SERVIDOR-PUBLICO.example` por esa URL HTTPS. **No colocar el token dentro del JSON.**
4. En IBM ir a **Integrations > Extensions > Build custom extension** e importar este archivo OpenAPI 3.0 en JSON.
5. Agregar la extensión al ambiente **Draft**, elegir **API key auth** y escribir el mismo token generado en el paso 1; el OpenAPI declara que se enviará en la cabecera `X-Libreria-Token`.
6. Probar en IBM las operaciones `listarCategorias`, `consultarLibros`, `recomendarLibros`, `consultarDisponibilidad` y `consultarPoliticas`.
7. Para pruebas locales, sin exponer la web, comprobar desde PowerShell la API (reemplazando el puerto):

```powershell
Invoke-RestMethod "http://localhost:5207/api/watson/catalogo/disponibilidad?titulo=Dracula" -Headers @{ "X-Libreria-Token" = $token }
```

Sin token, la API debe responder **401**. Si falta la configuración del token, responderá **401** a todos.

## Paso 4. Crear las acciones conversacionales

Abrir `Watson/FLUJOS_PARA_CREAR_EN_WATSON.md` y crear las acciones indicadas. Para cada consulta de disponibilidad, incluso una pregunta de seguimiento, llamar a `consultarDisponibilidad` y presentar su `mensaje` solo si la llamada tuvo éxito. Si la consulta falla, indicar que el estado no se pudo comprobar y ofrecer el enlace al catálogo. Mantener estas consultas en las acciones conectadas a la API, sin reutilizar respuestas anteriores ni configurar respuestas fijas de disponibilidad.

Al terminar, publicar las acciones en el entorno **Live** y configurar también la extensión en Live si el producto lo requiere.

## Paso 5. Evidencias para el Proyecto Integrador

- Captura de `/Asistente` con las selecciones y recomendaciones en MySQL.
- Captura del web chat de IBM incrustado en la web.
- Capturas del editor de acciones, extensión y variables devueltas.
- Respuestas reales a: «Recomiéndame un libro de terror para alquilar por menos de S/ 15», «¿Tienen Dune?», «¿Cuántos días dura el alquiler?».
- Prueba de token incorrecto -> 401; búsqueda sin coincidencias -> 0 resultados; presupuesto bajo -> 0 resultados; stock 0 -> no recomendado.
- Exportar desde **IBM > Actions > Upload/Download** el JSON oficial del Skill / acciones. **El OpenAPI incluido NO reemplaza ese archivo de exportación.**

## Seguridad y límites

- La API de Watson solo accede a `Libros` y `Categorias` y solo dispone de rutas GET.
- No lee compras ni datos personales, no cambia stock y no administra usuarios.
- Tiene protección con token en cabecera y un límite global de 120 solicitudes/minuto (mejora: usar política por cliente para producción si fuera necesario).
- Mantén token, conexión MySQL y secretos fuera del repositorio. Rotar en caso de exposición.
- Antes de publicar el proyecto, verificar privacidad, HTTPS, acceso administrativo y condiciones reales de uso.

## Fuentes oficiales IBM

- Extensiones: https://cloud.ibm.com/docs/watson-assistant?topic=watson-assistant-build-custom-extension
- Configurar extensión: https://cloud.ibm.com/docs/watson-assistant?topic=watson-assistant-add-custom-extension
- Llamar extensión: https://cloud.ibm.com/docs/watson-assistant?topic=watson-assistant-call-extension
- Chat embebido: https://web-chat.global.assistant.watson.cloud.ibm.com/docs.html?to=api-configuration
- Exportación JSON de acciones: https://cloud.ibm.com/docs/watson-assistant?topic=watson-assistant-upload-download-actions
