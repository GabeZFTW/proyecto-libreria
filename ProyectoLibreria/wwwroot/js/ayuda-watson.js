(() => {
    const panel = document.getElementById('asistente-libreria');
    const boton = document.getElementById('asistente-libreria-chat');
    const estado = document.getElementById('asistente-libreria-estado');
    let chatDisponible;

    boton.addEventListener('click', async () => {
        boton.disabled = true;
        estado.textContent = 'Conectando con el chat…';
        try {
            chatDisponible ??= cargarChat().catch(error => {
                chatDisponible = undefined;
                throw error;
            });

            const chat = await chatDisponible;
            await chat.changeView({ mainWindow: true, launcher: false });
            panel.open = false;
            estado.textContent = '';
        } catch {
            estado.textContent = 'El chat no está disponible por ahora. Puedes buscar un libro o consultar la guía.';
        } finally {
            boton.disabled = false;
        }
    });

    function cargarChat() {
        return new Promise((resolve, reject) => {
            const script = document.createElement('script');
            let finalizado = false;
            const espera = window.setTimeout(rechazarCarga, 10000);

            function rechazarCarga() {
                finalizado = true;
                window.clearTimeout(espera);
                script.remove();
                reject(new Error('No se pudo cargar el chat de la librería'));
            }

            window.watsonAssistantChatOptions = {
                integrationID: boton.dataset.integrationId,
                serviceInstanceID: boton.dataset.serviceId,
                region: boton.dataset.region,
                showLauncher: false,
                ...(boton.dataset.subscriptionId ? { subscriptionID: boton.dataset.subscriptionId } : {}),
                onLoad: async (instance) => {
                    if (finalizado) return;
                    try {
                        await instance.render();
                        if (finalizado) return;
                        finalizado = true;
                        window.clearTimeout(espera);
                        resolve(instance);
                    } catch {
                        rechazarCarga();
                    }
                }
            };

            script.src = 'https://web-chat.global.assistant.watson.appdomain.cloud/versions/' +
                encodeURIComponent(boton.dataset.clientVersion) + '/WatsonAssistantChatEntry.js';
            script.async = true;
            script.onerror = rechazarCarga;
            document.head.appendChild(script);
        });
    }
})();
