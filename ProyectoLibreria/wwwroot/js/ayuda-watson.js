(() => {
    const ayuda = document.getElementById('ayuda-libreria');
    if (!ayuda?.dataset.integrationId) return;

    // Se carga al pedir ayuda. El enlace local también funciona sin el servicio de IBM.
    let cargando;
    ayuda.addEventListener('click', async (event) => {
        if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
        event.preventDefault();
        if (ayuda.getAttribute('aria-busy') === 'true') return;

        ayuda.setAttribute('aria-busy', 'true');
        try {
            cargando ??= cargarChat();
            const chat = await cargando;
            await chat.changeView({ mainWindow: true, launcher: false });
        } catch {
            window.location.assign(ayuda.href);
        } finally {
            ayuda.removeAttribute('aria-busy');
        }
    });

    function cargarChat() {
        return new Promise((resolve, reject) => {
            const script = document.createElement('script');
            const timeout = window.setTimeout(() => reject(new Error('Tiempo de espera del chat')), 10000);
            window.watsonAssistantChatOptions = {
                integrationID: ayuda.dataset.integrationId,
                serviceInstanceID: ayuda.dataset.serviceId,
                region: ayuda.dataset.region,
                showLauncher: false,
                ...(ayuda.dataset.subscriptionId ? { subscriptionID: ayuda.dataset.subscriptionId } : {}),
                onLoad: async (instance) => {
                    try {
                        await instance.render();
                        resolve(instance);
                    } catch (error) {
                        reject(error);
                    } finally {
                        window.clearTimeout(timeout);
                    }
                }
            };
            script.src = 'https://web-chat.global.assistant.watson.appdomain.cloud/versions/' +
                encodeURIComponent(ayuda.dataset.clientVersion) + '/WatsonAssistantChatEntry.js';
            script.async = true;
            script.onerror = () => {
                window.clearTimeout(timeout);
                reject(new Error('No se pudo cargar el chat'));
            };
            document.head.appendChild(script);
        });
    }
})();
