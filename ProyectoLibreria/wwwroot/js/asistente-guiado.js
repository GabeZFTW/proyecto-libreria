(() => {
    const details = document.getElementById('asistente-libreria');
    if (!details) return;

    const btnCerrar = document.getElementById('asistente-cerrar-btn');
    const saludoSub = document.getElementById('asistente-saludo-sub');
    const alertaUsuario = document.getElementById('asistente-alerta-usuario');
    const chatLog = document.getElementById('asistente-chat-log');
    const chatOpciones = document.getElementById('asistente-chat-opciones');
    const btnReiniciar = document.getElementById('asistente-quiz-reiniciar');
    const tabBtns = details.querySelectorAll('[data-asistente-tab]');
    const panes = details.querySelectorAll('[data-asistente-pane]');
    const citaContenedor = document.getElementById('cita-contenedor');
    const citaAnimoBtns = details.querySelectorAll('[data-cita-animo]');
    const iaChatLog = document.getElementById('ia-chat-log');
    const iaChatForm = document.getElementById('ia-chat-form');
    const iaChatInput = document.getElementById('ia-chat-input');
    const iaChatSend = document.getElementById('ia-chat-send');
    const iaSugerencias = document.getElementById('ia-sugerencias');
    const iaPromptBtns = details.querySelectorAll('[data-ia-prompt]');
    const csrfHolder = document.getElementById('asistente-csrf-holder');

    let iniciado = false;
    let quizIniciado = false;
    let resumenUsuario = null;
    let respuestas = {};
    let pasoActual = 0;
    let citaAnimoActual = '';
    let citaUltimoId = null;
    let historialIa = [];
    let iaEnviando = false;

    const PASOS = [
        {
            campo: 'estadoAnimo',
            pregunta: '¿Qué te provoca leer hoy?',
            opciones: [
                { valor: 'aventura', texto: 'Aventura y fantasía' },
                { valor: 'suspenso', texto: 'Suspenso y terror' },
                { valor: 'reflexion', texto: 'Reflexión y clásicos' },
                { valor: 'emocional', texto: 'Emoción y romance' },
                { valor: 'aprender', texto: 'Aprender y crecer' },
                { valor: '', texto: 'Sorpréndeme' }
            ]
        },
        {
            campo: 'ritmoExtension',
            pregunta: '¿Cuánto tiempo y ritmo prefieres?',
            opciones: [
                { valor: 'agil|corta', texto: 'Corto y ágil (~2-4 h)' },
                { valor: 'equilibrado|media', texto: 'Equilibrado (~5-7 h)' },
                { valor: 'inmersivo|larga', texto: 'Largo e inmersivo (+8 h)' },
                { valor: '|', texto: 'Me da igual' }
            ]
        },
        {
            campo: 'modalidad',
            pregunta: '¿Cómo prefieres llevar tu libro?',
            opciones: [
                { valor: 'alquiler', texto: 'Alquilar 30 días (más económico)' },
                { valor: 'compra', texto: 'Comprar para conservar' }
            ]
        },
        {
            campo: 'presupuesto',
            pregunta: () => respuestas.modalidad === 'compra'
                ? '¿Tienes un presupuesto máximo para comprar? (Libros desde S/ 30)'
                : '¿Tienes un presupuesto máximo para alquilar? (Alquiler desde S/ 8)',
            opciones: () => respuestas.modalidad === 'compra'
                ? [
                    { valor: '40', texto: 'Hasta S/ 40' },
                    { valor: '55', texto: 'Hasta S/ 55' },
                    { valor: '', texto: 'Sin límite de precio' }
                ]
                : [
                    { valor: '10', texto: 'Hasta S/ 10' },
                    { valor: '15', texto: 'Hasta S/ 15' },
                    { valor: '', texto: 'Sin límite de precio' }
                ]
        }
    ];

    function cambiarTab(nombre) {
        tabBtns.forEach(b => {
            const activo = b.dataset.asistenteTab === nombre;
            b.classList.toggle('active', activo);
            b.setAttribute('aria-selected', activo ? 'true' : 'false');
        });
        panes.forEach(p => {
            p.classList.toggle('d-none', p.dataset.asistentePane !== nombre);
        });
        if (nombre === 'quiz' && !quizIniciado) {
            quizIniciado = true;
            iniciarQuiz();
        }
        if (nombre === 'cita' && citaContenedor.childElementCount === 0) {
            cargarCitaACiegas();
        }
        if (nombre === 'chat') {
            setTimeout(() => iaChatInput?.focus(), 60);
        }
    }

    tabBtns.forEach(b => b.addEventListener('click', () => cambiarTab(b.dataset.asistenteTab)));
    btnCerrar?.addEventListener('click', () => { details.open = false; });

    window.abrirAsistenteLibreria = (tab = 'chat') => {
        details.open = true;
        inicializarSiFalta();
        cambiarTab(tab);
    };

    details.addEventListener('toggle', () => {
        if (details.open) inicializarSiFalta();
    });

    async function inicializarSiFalta() {
        if (iniciado) return;
        iniciado = true;
        try {
            const resp = await fetch('/Asistente/ResumenUsuario', { headers: { Accept: 'application/json' } });
            if (resp.ok) {
                resumenUsuario = await resp.json();
                mostrarSaludoContextual(resumenUsuario);
            }
        } catch {
            // Saludo estándar si falla la red
        }
    }

    // --- TAB 1: CHAT IA (GEMINI + CATÁLOGO REAL) ---
    function obtenerCsrfToken() {
        return csrfHolder?.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
    }

    function agregarBurbujaIa(tipo, texto) {
        if (!iaChatLog) return null;
        const div = document.createElement('div');
        div.className = tipo === 'user' ? 'asistente-msg asistente-msg-user' : 'asistente-msg asistente-msg-bot';
        div.textContent = texto;
        iaChatLog.appendChild(div);
        iaChatLog.scrollTop = iaChatLog.scrollHeight;
        return div;
    }

    function agregarLibrosSugeridosIa(libros) {
        if (!iaChatLog || !Array.isArray(libros) || libros.length === 0) return;
        const wrap = document.createElement('div');
        wrap.className = 'd-flex flex-column gap-1 mt-1';
        libros.forEach(libro => {
            const a = document.createElement('a');
            a.href = libro.urlDetalles;
            a.className = 'ia-book-chip text-decoration-none d-flex justify-content-between align-items-center gap-2';

            const left = document.createElement('div');
            left.className = 'min-w-0';
            const t = document.createElement('div');
            t.className = 'fw-semibold small text-truncate text-dark';
            t.textContent = libro.titulo;
            const sub = document.createElement('div');
            sub.className = 'extra-small text-muted text-truncate';
            sub.textContent = `${libro.autor} · Alq. S/ ${Number(libro.precioAlquiler).toFixed(2)} · Comp. S/ ${Number(libro.precioCompra).toFixed(2)}`;
            left.append(t, sub);

            const cta = document.createElement('span');
            cta.className = 'badge rounded-pill text-bg-light border flex-shrink-0';
            cta.textContent = libro.stock > 0 ? 'Ver' : 'Agotado';

            a.append(left, cta);
            wrap.appendChild(a);
        });
        iaChatLog.appendChild(wrap);
        iaChatLog.scrollTop = iaChatLog.scrollHeight;
    }

    async function enviarPreguntaIa(texto) {
        const pregunta = (texto || '').trim();
        if (!pregunta || iaEnviando) return;

        iaEnviando = true;
        if (iaSugerencias) iaSugerencias.classList.add('d-none');
        agregarBurbujaIa('user', pregunta);
        if (iaChatInput) {
            iaChatInput.value = '';
            iaChatInput.disabled = true;
        }
        if (iaChatSend) iaChatSend.disabled = true;

        const esperando = agregarBurbujaIa('bot', 'Consultando el catálogo...');

        try {
            const resp = await fetch('/Asistente/PreguntarIA', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Accept': 'application/json',
                    'RequestVerificationToken': obtenerCsrfToken()
                },
                body: JSON.stringify({
                    pregunta,
                    historial: historialIa.slice(-6)
                })
            });

            if (!resp.ok) throw new Error('Error al consultar');
            const data = await resp.json();
            const respuestaTexto = data.respuesta || 'No pude generar una respuesta en este momento.';
            if (esperando) esperando.textContent = respuestaTexto;

            historialIa.push({ rol: 'user', texto: pregunta });
            historialIa.push({ rol: 'bot', texto: respuestaTexto });
            if (historialIa.length > 10) historialIa = historialIa.slice(-10);

            agregarLibrosSugeridosIa(data.librosRelacionados);
        } catch {
            if (esperando) {
                esperando.textContent = 'Hubo un problema de conexión al consultar. Puedes intentar de nuevo o usar el Quiz guiado.';
            }
        } finally {
            iaEnviando = false;
            if (iaChatInput) {
                iaChatInput.disabled = false;
                iaChatInput.focus();
            }
            if (iaChatSend) iaChatSend.disabled = false;
            if (iaChatLog) iaChatLog.scrollTop = iaChatLog.scrollHeight;
        }
    }

    iaChatForm?.addEventListener('submit', e => {
        e.preventDefault();
        enviarPreguntaIa(iaChatInput?.value || '');
    });

    iaPromptBtns.forEach(btn => {
        btn.addEventListener('click', () => enviarPreguntaIa(btn.dataset.iaPrompt || ''));
    });

    function mostrarSaludoContextual(info) {
        if (!info || !info.autenticado) return;
        if (info.nombre) saludoSub.textContent = `Hola, ${info.nombre} · Asistente personalizado`;
        const avisos = [];
        if (info.alquileresPendientes > 0) {
            avisos.push(`Tienes ${info.alquileresPendientes} alquiler(es) activo(s) — puedes convertirlos a compra desde Mi perfil.`);
        }
        if (info.avisosSinLeer > 0) {
            avisos.push(`Tienes ${info.avisosSinLeer} aviso(s) de libros disponibles.`);
        }
        if (avisos.length > 0) {
            alertaUsuario.textContent = avisos.join(' ');
            alertaUsuario.classList.remove('d-none');
        }
    }

    function agregarBurbuja(tipo, texto) {
        const div = document.createElement('div');
        div.className = tipo === 'user' ? 'asistente-msg asistente-msg-user' : 'asistente-msg asistente-msg-bot';
        div.textContent = texto;
        chatLog.appendChild(div);
        chatLog.scrollTop = chatLog.scrollHeight;
    }

    function iniciarQuiz() {
        respuestas = {};
        pasoActual = 0;
        chatLog.innerHTML = '';
        chatOpciones.innerHTML = '';
        const saludo = resumenUsuario?.autenticado && resumenUsuario?.nombre
            ? `Hola ${resumenUsuario.nombre}, responde 4 preguntas rápidas y te muestro tus mejores opciones.`
            : 'Responde 4 preguntas rápidas y te muestro los libros que mejor encajan contigo.';
        agregarBurbuja('bot', saludo);
        mostrarPaso();
    }

    function mostrarPaso() {
        chatOpciones.innerHTML = '';
        if (pasoActual >= PASOS.length) {
            consultarRecomendaciones();
            return;
        }
        const paso = PASOS[pasoActual];
        const textoPregunta = typeof paso.pregunta === 'function' ? paso.pregunta() : paso.pregunta;
        const listaOpciones = typeof paso.opciones === 'function' ? paso.opciones() : paso.opciones;
        agregarBurbuja('bot', `${pasoActual + 1}/4 · ${textoPregunta}`);

        listaOpciones.forEach(op => {
            const btn = document.createElement('button');
            btn.type = 'button';
            btn.className = 'btn btn-sm btn-outline-primary rounded-pill';
            btn.textContent = op.texto;
            btn.addEventListener('click', () => {
                agregarBurbuja('user', op.texto);
                if (paso.campo === 'ritmoExtension') {
                    const [r, e] = op.valor.split('|');
                    respuestas.ritmo = r || '';
                    respuestas.extension = e || '';
                } else {
                    respuestas[paso.campo] = op.valor;
                }
                pasoActual++;
                mostrarPaso();
            });
            chatOpciones.appendChild(btn);
        });
    }

    async function consultarRecomendaciones() {
        agregarBurbuja('bot', 'Analizando el catálogo y tus preferencias…');
        const params = new URLSearchParams();
        if (respuestas.estadoAnimo) params.set('estadoAnimo', respuestas.estadoAnimo);
        if (respuestas.ritmo) params.set('ritmo', respuestas.ritmo);
        if (respuestas.extension) params.set('extension', respuestas.extension);
        if (respuestas.modalidad) params.set('modalidad', respuestas.modalidad);
        if (respuestas.presupuesto) params.set('presupuesto', respuestas.presupuesto);

        try {
            const resp = await fetch('/Asistente/RecomendarGuiado?' + params.toString(), {
                headers: { Accept: 'application/json' }
            });
            if (!resp.ok) throw new Error('Error de red');
            const data = await resp.json();
            agregarBurbuja('bot', data.resumenBusqueda);
            renderResultadosQuiz(data.recomendaciones || [], respuestas.modalidad === 'compra');
        } catch {
            agregarBurbuja('bot', 'No pude consultar las recomendaciones en este momento. Intenta de nuevo.');
        }
    }

    function renderResultadosQuiz(lista, esCompra) {
        if (lista.length === 0) {
            agregarBurbuja('bot', 'No encontré libros disponibles con esos criterios. Prueba reiniciando el quiz.');
            return;
        }
        const wrap = document.createElement('div');
        wrap.className = 'd-grid gap-2 mt-2';

        lista.forEach(item => {
            const card = document.createElement('div');
            card.className = 'card border-primary-subtle shadow-sm';

            const body = document.createElement('div');
            body.className = 'card-body p-2 d-flex gap-2 align-items-start';

            const img = document.createElement('img');
            img.src = item.imagenUrl;
            img.alt = item.titulo;
            img.className = 'rounded asistente-thumb';

            const info = document.createElement('div');
            info.className = 'flex-grow-1 min-w-0';

            const topRow = document.createElement('div');
            topRow.className = 'd-flex justify-content-between align-items-center gap-1 mb-1';
            const badgeMatch = document.createElement('span');
            badgeMatch.className = 'badge bg-success';
            badgeMatch.textContent = `${item.afinidadPorcentaje}% afinidad`;
            const metaTime = document.createElement('small');
            metaTime.className = 'text-muted';
            metaTime.textContent = `~${item.horasLectura} h · ${item.ritmoEtiqueta}`;
            topRow.append(badgeMatch, metaTime);

            const titulo = document.createElement('div');
            titulo.className = 'fw-bold small text-truncate';
            titulo.title = item.titulo;
            titulo.textContent = item.titulo;

            const autor = document.createElement('div');
            autor.className = 'text-muted extra-small mb-1';
            autor.textContent = `${item.autor} · ${item.categoria}` +
                (item.promedioEstrellas ? ` · ★ ${item.promedioEstrellas}` : '');

            const motivo = document.createElement('p');
            motivo.className = 'small text-primary mb-1 lh-sm';
            motivo.textContent = item.motivo;

            const foot = document.createElement('div');
            foot.className = 'd-flex justify-content-between align-items-center mt-1';
            const precio = document.createElement('span');
            precio.className = 'small fw-bold';
            precio.textContent = esCompra
                ? `Comprar: S/ ${item.precioCompra.toFixed(2)}`
                : `Alquilar: S/ ${item.precioAlquiler.toFixed(2)}`;
            const link = document.createElement('a');
            link.href = item.urlDetalles;
            link.className = 'btn btn-primary btn-sm py-0 px-2';
            link.textContent = 'Ver libro';
            foot.append(precio, link);

            info.append(topRow, titulo, autor, motivo, foot);
            body.append(img, info);
            card.appendChild(body);
            wrap.appendChild(card);
        });

        chatLog.appendChild(wrap);
        chatLog.scrollTop = chatLog.scrollHeight;

        const btnCita = document.createElement('button');
        btnCita.type = 'button';
        btnCita.className = 'btn btn-sm btn-outline-secondary rounded-pill';
        btnCita.textContent = 'Probar cita a ciegas';
        btnCita.addEventListener('click', () => cambiarTab('cita'));
        chatOpciones.appendChild(btnCita);
    }

    btnReiniciar?.addEventListener('click', iniciarQuiz);

    // --- TAB 2: CITA A CIEGAS ---
    citaAnimoBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            citaAnimoActual = btn.dataset.citaAnimo || '';
            citaAnimoBtns.forEach(b => {
                const activo = b === btn;
                b.classList.toggle('btn-primary', activo);
                b.classList.toggle('btn-outline-primary', !activo);
            });
            cargarCitaACiegas();
        });
    });

    async function cargarCitaACiegas() {
        citaContenedor.innerHTML = '<div class="text-center py-3 text-muted small">Envolviendo tu libro sorpresa…</div>';
        const params = new URLSearchParams();
        if (citaAnimoActual) params.set('estadoAnimo', citaAnimoActual);
        if (citaUltimoId) params.set('excluirLibroId', String(citaUltimoId));

        try {
            const resp = await fetch('/Asistente/CitaACiegas?' + params.toString(), {
                headers: { Accept: 'application/json' }
            });
            if (!resp.ok) throw new Error('Sin libros');
            const libro = await resp.json();
            citaUltimoId = libro.libroId;
            renderCitaOculta(libro);
        } catch {
            citaContenedor.innerHTML = '<div class="alert alert-warning small mb-0">No se encontró un libro disponible para la cita a ciegas.</div>';
        }
    }

    function renderCitaOculta(libro) {
        citaContenedor.innerHTML = '';
        const card = document.createElement('div');
        card.className = 'cita-ciegas-card rounded-3 p-3';

        const header = document.createElement('div');
        header.className = 'd-flex justify-content-between align-items-center mb-2 pb-2 border-bottom border-secondary-subtle';
        const tag = document.createElement('span');
        tag.className = 'lf-kraft-tag';
        tag.textContent = libro.categoria;
        const meta = document.createElement('small');
        meta.className = 'lf-kraft-meta';
        meta.textContent = `~${libro.horasLectura} h · ${libro.ritmoEtiqueta}`;
        header.append(tag, meta);

        const title = document.createElement('h3');
        title.className = 'h6 fw-bold mb-1';
        title.textContent = 'Libro envuelto para ti';

        const sub = document.createElement('div');
        sub.className = 'extra-small lf-kraft-meta mb-2';
        sub.textContent = 'Notas del librero (sin spoilers):';

        const ul = document.createElement('ul');
        ul.className = 'small ps-3 mb-3 lf-kraft-notes';
        (libro.pistas || []).forEach(pista => {
            const li = document.createElement('li');
            li.className = 'mb-1';
            li.textContent = pista;
            ul.appendChild(li);
        });

        const acciones = document.createElement('div');
        acciones.className = 'd-flex gap-2';

        const btnRevelar = document.createElement('button');
        btnRevelar.type = 'button';
        btnRevelar.className = 'btn btn-brand btn-sm flex-grow-1';
        btnRevelar.textContent = 'Destapar libro';
        btnRevelar.addEventListener('click', () => renderCitaRevelada(libro));

        const btnOtro = document.createElement('button');
        btnOtro.type = 'button';
        btnOtro.className = 'btn btn-outline-secondary btn-sm bg-white';
        btnOtro.textContent = 'Otro';
        btnOtro.addEventListener('click', () => cargarCitaACiegas());

        acciones.append(btnRevelar, btnOtro);
        card.append(header, title, sub, ul, acciones);
        citaContenedor.appendChild(card);
    }

    function renderCitaRevelada(libro) {
        citaContenedor.innerHTML = '';
        const card = document.createElement('div');
        card.className = 'card shadow-sm';

        const body = document.createElement('div');
        body.className = 'card-body p-3';

        const top = document.createElement('div');
        top.className = 'd-flex gap-3 mb-2';

        const img = document.createElement('img');
        img.src = libro.imagenUrl;
        img.alt = libro.titulo;
        img.className = 'rounded shadow-sm asistente-thumb-lg';

        const info = document.createElement('div');
        const badge = document.createElement('span');
        badge.className = 'lf-cat-pill mb-1';
        badge.textContent = `Descubierto · ${libro.categoria}`;
        const h3 = document.createElement('h3');
        h3.className = 'h6 fw-bold mb-1';
        h3.textContent = libro.titulo;
        const autor = document.createElement('div');
        autor.className = 'small text-muted mb-1';
        autor.textContent = libro.autor;
        const stock = document.createElement('div');
        stock.className = 'small fw-semibold tabular-nums';
        stock.style.color = '#9E2223';
        stock.textContent = `Alquiler S/ ${libro.precioAlquiler.toFixed(2)} · Compra S/ ${libro.precioCompra.toFixed(2)}`;
        info.append(badge, h3, autor, stock);
        top.append(img, info);

        const sinopsis = document.createElement('p');
        sinopsis.className = 'small text-body-secondary mb-3';
        sinopsis.textContent = libro.sinopsisCorta;

        const acciones = document.createElement('div');
        acciones.className = 'd-flex gap-2';
        const ver = document.createElement('a');
        ver.href = libro.urlDetalles;
        ver.className = 'btn btn-brand btn-sm flex-grow-1';
        ver.textContent = 'Ver ficha del libro';
        const otro = document.createElement('button');
        otro.type = 'button';
        otro.className = 'btn btn-outline-secondary btn-sm';
        otro.textContent = 'Otra cita';
        otro.addEventListener('click', () => cargarCitaACiegas());

        acciones.append(ver, otro);
        body.append(top, sinopsis, acciones);
        card.appendChild(body);
        citaContenedor.appendChild(card);
    }
})();
