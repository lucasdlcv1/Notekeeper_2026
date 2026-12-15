// Tema automático/manual e editor de checklist da nota.
(function () {
    var STORAGE_KEY = "notekeeper-theme";
    var ORDER = ["system", "light", "dark"];
    var LABELS = {
        system: "Sistema",
        light: "Claro",
        dark: "Escuro"
    };

    function readPreference() {
        try {
            var saved = window.localStorage.getItem(STORAGE_KEY);
            if (ORDER.indexOf(saved) !== -1) {
                return saved;
            }
        } catch (error) {
            // localStorage indisponível: segue o tema do sistema.
        }

        return "system";
    }

    function savePreference(preference) {
        try {
            window.localStorage.setItem(STORAGE_KEY, preference);
        } catch (error) {
            // Sem persistência: mantém a preferência apenas na página atual.
        }
    }

    function systemPrefersDark() {
        return Boolean(
            window.matchMedia &&
            window.matchMedia("(prefers-color-scheme: dark)").matches);
    }

    function resolveTheme(preference) {
        if (preference === "light" || preference === "dark") {
            return preference;
        }

        return systemPrefersDark() ? "dark" : "light";
    }

    function applyTheme(preference) {
        document.documentElement.setAttribute(
            "data-bs-theme",
            resolveTheme(preference));
        document.documentElement.setAttribute(
            "data-theme-preference",
            preference);

        var button = document.getElementById("theme-toggle");
        if (!button) {
            return;
        }

        var label = LABELS[preference] || LABELS.system;

        button.setAttribute(
            "aria-label",
            "Tema atual: " + label + ". Clique para alternar entre Sistema, Claro e Escuro.");
        button.setAttribute("title", "Tema atual: " + label);
    }

    function initTheme() {
        var preference = readPreference();
        applyTheme(preference);

        var button = document.getElementById("theme-toggle");
        if (button) {
            button.addEventListener("click", function () {
                var nextIndex = (ORDER.indexOf(preference) + 1) % ORDER.length;
                preference = ORDER[nextIndex];
                savePreference(preference);
                applyTheme(preference);
            });
        }

        var mediaQuery = window.matchMedia
            ? window.matchMedia("(prefers-color-scheme: dark)")
            : null;

        if (mediaQuery) {
            var handleSystemChange = function () {
                if (preference === "system") {
                    applyTheme("system");
                }
            };

            if (mediaQuery.addEventListener) {
                mediaQuery.addEventListener("change", handleSystemChange);
            } else if (mediaQuery.addListener) {
                mediaQuery.addListener(handleSystemChange);
            }
        }
    }

    function initChecklistEditor() {
        var useChecklist = document.getElementById("UsarChecklist");
        var editor = document.getElementById("checklist-editor");
        var warning = document.getElementById("checklist-removal-warning");
        var addButton = document.getElementById("add-checklist-item");
        var rowsContainer = document.getElementById("checklist-rows");
        var template = document.getElementById("checklist-row-template");

        if (!useChecklist || !editor || !addButton || !rowsContainer || !template) {
            return;
        }

        var MAX_ITEMS = 50;

        function getRows() {
            return Array.prototype.slice.call(
                rowsContainer.querySelectorAll("[data-checklist-row]"));
        }

        function hasAnyItems() {
            return getRows().some(function (row) {
                var idInput = row.querySelector('input[name$=".Id"]');
                var textInput = row.querySelector('input[type="text"]');

                return (idInput && idInput.value !== "0") ||
                    (textInput && textInput.value.trim() !== "");
            });
        }

        function updateAddButton() {
            addButton.disabled = getRows().length >= MAX_ITEMS;
        }

        function reindexRows() {
            getRows().forEach(function (row, index) {
                var inputs = row.querySelectorAll("[name]");
                inputs.forEach(function (input) {
                    input.name = input.name.replace(
                        /Checklist\[[^\]]+\]/,
                        "Checklist[" + index + "]");
                });
            });

            updateAddButton();
        }

        function updateVisibility() {
            var isUsing = useChecklist.checked;
            editor.classList.toggle("d-none", !isUsing);

            if (warning) {
                warning.classList.toggle(
                    "d-none",
                    isUsing || !hasAnyItems());
            }
        }

        function createRow() {
            var fragment = template.content.cloneNode(true);
            rowsContainer.appendChild(fragment);
        }

        useChecklist.addEventListener("change", updateVisibility);

        addButton.addEventListener("click", function () {
            if (getRows().length >= MAX_ITEMS) {
                return;
            }

            createRow();
            reindexRows();
            updateVisibility();

            var rows = getRows();
            var lastRow = rows[rows.length - 1];
            var input = lastRow
                ? lastRow.querySelector('input[type="text"]')
                : null;

            if (input) {
                input.focus();
            }
        });

        rowsContainer.addEventListener("click", function (event) {
            var target = event.target;
            if (!target || !target.closest) {
                return;
            }

            var removeButton = target.closest(".checklist-remove");
            if (!removeButton) {
                return;
            }

            var row = removeButton.closest("[data-checklist-row]");
            if (!row) {
                return;
            }

            row.remove();

            if (getRows().length === 0) {
                createRow();
            }

            reindexRows();
            updateVisibility();
        });

        reindexRows();
        updateVisibility();
    }

    function initCategoryFilter() {
        var form = document.getElementById("category-filter");
        var search = document.getElementById("category-filter-search");
        var clearButton = document.getElementById("clear-category-search");
        var options = document.getElementById("category-filter-options");
        var emptyMessage = document.getElementById("category-filter-empty");

        if (!form || !search || !options) {
            return;
        }

        var items = Array.prototype.slice.call(
            options.querySelectorAll("[data-category-item]"));
        var originalOrder = new Map();

        items.forEach(function (item, index) {
            originalOrder.set(item, index);
        });

        var SEARCH_STORAGE_KEY = "notekeeper-category-search";

        function saveSearch() {
            try {
                window.sessionStorage.setItem(SEARCH_STORAGE_KEY, search.value);
            } catch (error) { }
        }

        function clearSavedSearch() {
            try {
                window.sessionStorage.removeItem(SEARCH_STORAGE_KEY);
            } catch (error) { }
        }

        function restoreSearch() {
            var saved = null;
            try {
                saved = window.sessionStorage.getItem(SEARCH_STORAGE_KEY);
                window.sessionStorage.removeItem(SEARCH_STORAGE_KEY);
            } catch (error) { }
            if (saved) {
                search.value = saved;
            }
        }

        function orderedItems() {
            return Array.prototype.slice.call(
                options.querySelectorAll("[data-category-item]"));
        }

        function applyCap() {
            if (normalize(search.value.trim()) !== "") {
                return;
            }

            var largura = options.clientWidth;
            if (!largura) {
                return;
            }

            var gap = parseFloat(window.getComputedStyle(options).columnGap) || 0;
            var acumulado = 0;

            orderedItems().forEach(function (item) {
                item.classList.remove("is-capped");
            });

            orderedItems().forEach(function (item) {
                var larguraItem = item.offsetWidth;
                var necessario = acumulado === 0 ? larguraItem : acumulado + gap + larguraItem;

                if (isSelected(item) || necessario <= largura) {
                    item.classList.remove("is-capped");
                    acumulado = necessario;
                } else {
                    item.classList.add("is-capped");
                }
            });
        }

        function normalize(value) {
            return (value || "").normalize("NFD")
                .replace(/[\u0300-\u036f]/g, "")
                .toLowerCase();
        }

        function isSelected(item) {
            var checkbox = item.querySelector(".filter-check");
            return Boolean(checkbox && checkbox.checked);
        }

        function reorder() {
            items.slice().sort(function (a, b) {
                var selectedDifference =
                    (isSelected(a) ? 0 : 1) - (isSelected(b) ? 0 : 1);

                if (selectedDifference !== 0) {
                    return selectedDifference;
                }

                return originalOrder.get(a) - originalOrder.get(b);
            }).forEach(function (item) {
                options.appendChild(item);
            });
        }

        function applySearch() {
            var query = normalize(search.value.trim());

            items.forEach(function (item) {
                var matches = query === "" ||
                    normalize(item.getAttribute("data-category-name"))
                        .indexOf(query) !== -1;

                item.classList.toggle(
                    "is-hidden",
                    query !== "" && !isSelected(item) && !matches);

                item.classList.toggle("is-pinned", isSelected(item));
            });

            if (clearButton) {
                clearButton.classList.toggle("d-none", search.value.length === 0);
            }

            if (emptyMessage) {
                var hasVisibleItem = items.some(function (item) {
                    return !item.classList.contains("is-hidden");
                });

                emptyMessage.classList.toggle("d-none", hasVisibleItem);
            }

            if (query === "") {
                applyCap();
            } else {
                items.forEach(function (item) {
                    item.classList.remove("is-capped");
                });
            }
        }

        options.addEventListener("change", function (event) {
            var target = event.target;
            if (!target || !target.classList ||
                !target.classList.contains("filter-check")) {
                return;
            }

            reorder();
            applySearch();
            form.requestSubmit();
        });

        search.addEventListener("input", applySearch);

        if (clearButton) {
            clearButton.addEventListener("click", function () {
                search.value = "";
                applySearch();
                search.focus();
            });
        }

        search.addEventListener("keydown", function (event) {
            if (event.key === "Escape" && search.value !== "") {
                event.preventDefault();
                search.value = "";
                applySearch();
            }
        });

        var submitButton = form.querySelector('.filter-actions button[type="submit"]');
        if (submitButton) {
            submitButton.classList.add("d-none");
        }

        var limparLink = form.querySelector(".filter-actions a");
        if (limparLink) {
            limparLink.addEventListener("click", clearSavedSearch);
        }

        form.addEventListener("submit", saveSearch);

        var resizeTimer = null;
        window.addEventListener("resize", function () {
            if (resizeTimer) {
                clearTimeout(resizeTimer);
            }
            resizeTimer = setTimeout(applyCap, 120);
        });

        restoreSearch();
        reorder();
        applySearch();
    }

    function initEventFields() {
        var dateInput = document.getElementById("DataEvento");
        var timeInput = document.getElementById("HoraEvento");
        var reminderSelect = document.getElementById("AvisoMinutosAntes");

        if (!dateInput || !timeInput || !reminderSelect) {
            return;
        }

        var ajuda = document.getElementById("evento-ajuda");

        function atualizarAjuda(hasDate) {
            if (!ajuda) {
                return;
            }

            if (!hasDate) {
                ajuda.textContent =
                    "Informe a data para liberar o horário e a notificação. Sem data, a nota não tem evento.";
            } else if (timeInput.value === "") {
                ajuda.textContent =
                    "Sem horário, o evento é de dia inteiro e uma eventual notificação usa 09:00 como referência. Os avisos aparecem enquanto a aplicação estiver aberta.";
            } else {
                ajuda.textContent =
                    "Os avisos aparecem enquanto a aplicação estiver aberta.";
            }
        }

        function sync(clearValues) {
            var hasDate = dateInput.value !== "";

            if (!hasDate && clearValues) {
                timeInput.value = "";
                reminderSelect.value = "";
            }

            timeInput.disabled = !hasDate;
            reminderSelect.disabled = !hasDate;
            atualizarAjuda(hasDate);
        }

        var temValoresPreservados =
            timeInput.value !== "" || reminderSelect.value !== "";

        sync(false);

        if (dateInput.value === "" && temValoresPreservados) {
            // Mantém os valores digitados visíveis quando a validação falhou.
            timeInput.disabled = false;
            reminderSelect.disabled = false;
        }

        dateInput.addEventListener("change", function () {
            sync(true);
        });

        timeInput.addEventListener("change", function () {
            atualizarAjuda(dateInput.value !== "");
        });
    }

    function initNotifications() {
        var ENABLED_KEY = "notekeeper-notifications-enabled";
        var SEEN_KEY_PREFIX = "notekeeper-reminder-seen:";
        var CHECK_INTERVAL = 30000;
        var MAX_ATRASO = 24 * 60 * 60 * 1000;
        var notificationsEnabled = false;
        var memoriaAvisos = {};

        function storageGet(key) {
            try {
                return window.localStorage.getItem(key);
            } catch (error) {
                return null;
            }
        }

        function storageSet(key, value) {
            try {
                window.localStorage.setItem(key, value);
            } catch (error) {
                // Sem persistência: mantém a deduplicação apenas nesta sessão.
            }
        }

        function suportaNotificacoes() {
            return "Notification" in window;
        }

        function permissaoAtual() {
            return suportaNotificacoes()
                ? window.Notification.permission
                : "unsupported";
        }

        function readReminders() {
            var script = document.getElementById("reminders-data");
            if (!script) {
                return [];
            }

            try {
                var data = JSON.parse(script.textContent || "[]");
                return Array.isArray(data) ? data : [];
            } catch (error) {
                return [];
            }
        }

        function reminderLabel(minutos) {
            var labels = {
                5: "5 minutos antes",
                15: "15 minutos antes",
                30: "30 minutos antes",
                60: "1 hora antes",
                1440: "1 dia antes"
            };

            return labels[minutos] || "";
        }

        function formatarData(dataIso) {
            var partes = (dataIso || "").split("-");
            return partes.length === 3
                ? partes[2] + "/" + partes[1] + "/" + partes[0]
                : dataIso;
        }

        function eventoTexto(reminder) {
            return reminder.horaEvento
                ? "Evento em " + formatarData(reminder.dataEvento) +
                    " às " + reminder.horaEvento
                : "Evento de dia inteiro em " +
                    formatarData(reminder.dataEvento) + " (referência 09:00)";
        }

        function triggerTime(reminder) {
            var partesData = (reminder.dataEvento || "").split("-");
            if (partesData.length !== 3) {
                return NaN;
            }

            var hora = 9;
            var minuto = 0;

            if (reminder.horaEvento) {
                var partesHora = reminder.horaEvento.split(":");
                hora = Number(partesHora[0]);
                minuto = Number(partesHora[1] || 0);
            }

            var evento = new Date(
                Number(partesData[0]),
                Number(partesData[1]) - 1,
                Number(partesData[2]),
                hora,
                minuto,
                0,
                0);

            return evento.getTime() -
                Number(reminder.avisoMinutosAntes || 0) * 60000;
        }

        function avisoKey(reminder) {
            return SEEN_KEY_PREFIX +
                reminder.id + "|" +
                reminder.dataEvento + "|" +
                (reminder.horaEvento || "dia-inteiro") + "|" +
                reminder.avisoMinutosAntes;
        }

        function avisoJaExibido(key) {
            return memoriaAvisos[key] === true ||
                storageGet(key) === "true";
        }

        function marcarAvisoExibido(key) {
            memoriaAvisos[key] = true;
            storageSet(key, "true");
        }

        function anunciar(mensagem) {
            var feedback = document.getElementById("notification-feedback");
            if (feedback) {
                feedback.textContent = mensagem;
            }
        }

        function tituloNota(titulo) {
            return titulo && titulo.trim() !== ""
                ? titulo
                : "(Sem título)";
        }

        function atualizarBotao() {
            var button = document.getElementById("notification-toggle");
            if (!button) {
                return;
            }

            var permissao = permissaoAtual();
            var rotulo;

            if (permissao === "unsupported") {
                button.disabled = true;
                button.classList.remove("is-active");
                button.setAttribute("aria-pressed", "false");
                rotulo = "Notificações não suportadas neste navegador. Os avisos aparecem na página.";
            } else if (permissao === "denied") {
                button.disabled = false;
                button.classList.remove("is-active");
                button.setAttribute("aria-pressed", "false");
                rotulo = "Notificações bloqueadas pelo navegador. Os avisos aparecem na página.";
            } else if (notificationsEnabled && permissao === "granted") {
                button.disabled = false;
                button.classList.add("is-active");
                button.setAttribute("aria-pressed", "true");
                rotulo = "Notificações ativadas. Clique para desativar.";
            } else {
                button.disabled = false;
                button.classList.remove("is-active");
                button.setAttribute("aria-pressed", "false");
                rotulo = "Notificações desativadas. Clique para ativar.";
            }

            button.setAttribute("aria-label", rotulo);
            button.setAttribute("title", rotulo);
        }

        function criarBotaoDispensar(mensagem) {
            var closeButton = document.createElement("button");
            closeButton.type = "button";
            closeButton.className = "btn-close";
            closeButton.setAttribute("aria-label", "Dispensar aviso");
            closeButton.addEventListener("click", function () {
                mensagem.remove();
            });

            return closeButton;
        }

        function mostrarMensagemNaPagina(texto, tipo) {
            var container = document.getElementById("page-reminders");
            if (!container) {
                return;
            }

            var alerta = document.createElement("div");
            alerta.className = "alert alert-" + (tipo || "warning") +
                " alert-dismissible fade show reminder-alert";
            alerta.setAttribute("role", "status");

            var conteudo = document.createElement("span");
            conteudo.textContent = texto;
            alerta.appendChild(conteudo);
            alerta.appendChild(criarBotaoDispensar(alerta));
            container.appendChild(alerta);
            anunciar(texto);
        }

        function mostrarAvisoNaPagina(reminder, key) {
            var container = document.getElementById("page-reminders");
            if (!container) {
                return;
            }

            var alerta = document.createElement("div");
            alerta.className = "alert alert-warning alert-dismissible fade show reminder-alert";
            alerta.setAttribute("role", "alert");

            var titulo = document.createElement("strong");
            titulo.textContent = tituloNota(reminder.titulo);

            var texto = document.createElement("span");
            texto.className = "reminder-alert-texto";
            texto.textContent = " — " + eventoTexto(reminder) +
                (reminderLabel(reminder.avisoMinutosAntes)
                    ? " (" + reminderLabel(reminder.avisoMinutosAntes) + ")"
                    : "");

            var link = document.createElement("a");
            link.href = reminder.editUrl || reminder.dayUrl || "#";
            link.className = "alert-link ms-1";
            link.textContent = "Abrir nota";

            var conteudo = document.createElement("span");
            conteudo.appendChild(titulo);
            conteudo.appendChild(texto);
            conteudo.appendChild(link);

            alerta.appendChild(conteudo);
            alerta.appendChild(criarBotaoDispensar(alerta));
            container.appendChild(alerta);
            anunciar("Lembrete: " + tituloNota(reminder.titulo) + ". " + eventoTexto(reminder) + ".");
        }

        function mostrarNotificacao(reminder, key) {
            var titulo = tituloNota(reminder.titulo);
            var corpo = eventoTexto(reminder) +
                (reminderLabel(reminder.avisoMinutosAntes)
                    ? " · " + reminderLabel(reminder.avisoMinutosAntes)
                    : "");

            try {
                var notificacao = new window.Notification(titulo, {
                    body: corpo,
                    tag: key
                });

                notificacao.onclick = function () {
                    window.focus();
                    window.location.href = reminder.editUrl ||
                        reminder.dayUrl || "/";
                    notificacao.close();
                };

                anunciar("Notificação exibida: " + titulo + ". " + corpo + ".");
            } catch (error) {
                mostrarAvisoNaPagina(reminder, key);
            }
        }

        function verificarAvisos() {
            var agora = Date.now();
            var permissao = permissaoAtual();
            var usarNavegador = notificationsEnabled && permissao === "granted";

            readReminders().forEach(function (reminder) {
                var horario = triggerTime(reminder);

                if (!Number.isFinite(horario) ||
                    agora < horario ||
                    agora - horario > MAX_ATRASO) {
                    return;
                }

                var key = avisoKey(reminder);

                if (avisoJaExibido(key)) {
                    return;
                }

                marcarAvisoExibido(key);

                if (usarNavegador) {
                    mostrarNotificacao(reminder, key);
                } else {
                    mostrarAvisoNaPagina(reminder, key);
                }
            });
        }

        function solicitarPermissao() {
            return new Promise(function (resolve) {
                if (!suportaNotificacoes()) {
                    resolve("unsupported");
                    return;
                }

                try {
                    var resultado = window.Notification.requestPermission(
                        function (permissao) {
                            resolve(permissao);
                        });

                    if (resultado && typeof resultado.then === "function") {
                        resultado.then(resolve).catch(function () {
                            resolve(permissaoAtual());
                        });
                    }
                } catch (error) {
                    resolve(permissaoAtual());
                }
            });
        }

        function salvarPreferencia(ativa) {
            notificationsEnabled = ativa;
            storageSet(ENABLED_KEY, ativa ? "true" : "false");
        }

        function initButton() {
            var button = document.getElementById("notification-toggle");
            if (!button) {
                return;
            }

            notificationsEnabled = storageGet(ENABLED_KEY) === "true";
            atualizarBotao();

            button.addEventListener("click", function () {
                var permissao = permissaoAtual();

                if (permissao === "unsupported") {
                    mostrarMensagemNaPagina(
                        "Este navegador não oferece notificações. Os avisos continuarão aparecendo na página.",
                        "info");
                    return;
                }

                if (permissao === "denied") {
                    mostrarMensagemNaPagina(
                        "As notificações estão bloqueadas pelo navegador. Libere a permissão nas configurações do site ou continue usando os avisos na página.",
                        "info");
                    return;
                }

                if (permissao === "default") {
                    solicitarPermissao().then(function (resultado) {
                        if (resultado === "granted") {
                            salvarPreferencia(true);
                            atualizarBotao();
                            anunciar("Notificações ativadas.");
                            verificarAvisos();
                        } else {
                            salvarPreferencia(false);
                            atualizarBotao();
                            mostrarMensagemNaPagina(
                                "A permissão de notificações não foi concedida. Os avisos aparecerão na página.",
                                "info");
                        }
                    });

                    return;
                }

                salvarPreferencia(!notificationsEnabled);
                atualizarBotao();
                anunciar(notificationsEnabled
                    ? "Notificações ativadas."
                    : "Notificações desativadas.");

                if (notificationsEnabled) {
                    verificarAvisos();
                }
            });
        }

        initButton();
        verificarAvisos();

        window.setInterval(verificarAvisos, CHECK_INTERVAL);

        document.addEventListener("visibilitychange", function () {
            if (document.visibilityState === "visible") {
                verificarAvisos();
            }
        });
    }

    function initPeriodCalendar() {
        var button = document.getElementById("periodo-evento-btn");
        var panel = document.getElementById("periodo-calendario");
        var grade = document.getElementById("periodo-calendario-grade");
        var mesLabel = document.getElementById("periodo-calendario-mes");
        var inicioInput = document.getElementById("dataInicio");
        var fimInput = document.getElementById("dataFim");
        var label = document.getElementById("periodo-evento-label");
        var btnAnterior = document.getElementById("periodo-mes-anterior");
        var btnProximo = document.getElementById("periodo-mes-proximo");
        var btnLimpar = document.getElementById("periodo-limpar");
        var btnAplicar = document.getElementById("periodo-aplicar");

        if (!button || !panel || !grade || !inicioInput || !fimInput) {
            return;
        }

        var meses = [
            "janeiro", "fevereiro", "março", "abril", "maio", "junho",
            "julho", "agosto", "setembro", "outubro", "novembro", "dezembro"
        ];

        function parseIso(valor) {
            if (!valor) {
                return null;
            }
            var partes = valor.split("-");
            if (partes.length !== 3) {
                return null;
            }
            var data = new Date(Number(partes[0]), Number(partes[1]) - 1, Number(partes[2]));
            return isNaN(data.getTime()) ? null : data;
        }

        function pad(numero) {
            return (numero < 10 ? "0" : "") + numero;
        }

        function toIso(data) {
            return data.getFullYear() + "-" + pad(data.getMonth() + 1) + "-" + pad(data.getDate());
        }

        function formatar(data) {
            return pad(data.getDate()) + "/" + pad(data.getMonth() + 1);
        }

        function mesmoDia(a, b) {
            return !!a && !!b &&
                a.getFullYear() === b.getFullYear() &&
                a.getMonth() === b.getMonth() &&
                a.getDate() === b.getDate();
        }

        var selInicio = parseIso(inicioInput.value);
        var selFim = parseIso(fimInput.value);
        var hoje = new Date();
        hoje.setHours(0, 0, 0, 0);
        var visivel = selInicio
            ? new Date(selInicio.getFullYear(), selInicio.getMonth(), 1)
            : new Date(hoje.getFullYear(), hoje.getMonth(), 1);
        var preview = null;

        function atualizarLabel() {
            var texto = "";
            if (selInicio && selFim) {
                texto = mesmoDia(selInicio, selFim)
                    ? formatar(selInicio)
                    : formatar(selInicio) + " – " + formatar(selFim);
            } else if (selInicio) {
                texto = formatar(selInicio) + " – …";
            }
            if (label) {
                label.textContent = texto;
            }
            button.classList.toggle("is-active", !!(selInicio || selFim));
            button.setAttribute("aria-label", texto
                ? "Período do evento: " + texto + ". Clique para alterar."
                : "Selecionar período do evento");
        }

        function sincronizarInputs() {
            inicioInput.value = selInicio ? toIso(selInicio) : "";
            fimInput.value = selFim ? toIso(selFim) : "";
        }

        function render() {
            var ano = visivel.getFullYear();
            var mes = visivel.getMonth();
            if (mesLabel) {
                mesLabel.textContent = meses[mes] + " de " + ano;
            }

            var primeiro = new Date(ano, mes, 1);
            var deslocamento = (primeiro.getDay() + 6) % 7;
            var diasNoMes = new Date(ano, mes + 1, 0).getDate();
            var fimEfetivo = selFim || preview;
            var html = "";

            for (var vazio = 0; vazio < deslocamento; vazio++) {
                html += '<span class="periodo-dia is-empty"></span>';
            }

            for (var dia = 1; dia <= diasNoMes; dia++) {
                var data = new Date(ano, mes, dia);
                var classes = "periodo-dia";
                if (mesmoDia(data, hoje)) {
                    classes += " is-today";
                }
                if (selInicio && fimEfetivo && data > selInicio && data < fimEfetivo) {
                    classes += " in-range";
                }
                if (mesmoDia(data, selInicio)) {
                    classes += " is-start";
                }
                if (fimEfetivo && mesmoDia(data, fimEfetivo)) {
                    classes += " is-end";
                }
                html += '<button type="button" class="' + classes + '" data-dia="' + toIso(data) +
                    '" aria-label="' + dia + " de " + meses[mes] + '">' + dia + "</button>";
            }

            grade.innerHTML = html;
        }

        function abrir() {
            panel.hidden = false;
            button.setAttribute("aria-expanded", "true");
            render();
        }

        function fechar() {
            panel.hidden = true;
            button.setAttribute("aria-expanded", "false");
        }

        button.addEventListener("click", function () {
            if (panel.hidden) {
                abrir();
            } else {
                fechar();
            }
        });

        grade.addEventListener("click", function (event) {
            var alvo = event.target.closest("[data-dia]");
            if (!alvo) {
                return;
            }
            var data = parseIso(alvo.getAttribute("data-dia"));
            if (!data) {
                return;
            }
            if (!selInicio || (selInicio && selFim)) {
                selInicio = data;
                selFim = null;
            } else if (data >= selInicio) {
                selFim = data;
            } else {
                selInicio = data;
            }
            preview = null;
            sincronizarInputs();
            atualizarLabel();
            render();
        });

        grade.addEventListener("mouseover", function (event) {
            if (!selInicio || selFim) {
                return;
            }
            var alvo = event.target.closest("[data-dia]");
            if (!alvo) {
                return;
            }
            var data = parseIso(alvo.getAttribute("data-dia"));
            if (data && !mesmoDia(data, preview)) {
                preview = data;
                render();
            }
        });

        grade.addEventListener("mouseleave", function () {
            if (preview) {
                preview = null;
                render();
            }
        });

        if (btnAnterior) {
            btnAnterior.addEventListener("click", function () {
                visivel = new Date(visivel.getFullYear(), visivel.getMonth() - 1, 1);
                render();
            });
        }

        if (btnProximo) {
            btnProximo.addEventListener("click", function () {
                visivel = new Date(visivel.getFullYear(), visivel.getMonth() + 1, 1);
                render();
            });
        }

        if (btnLimpar) {
            btnLimpar.addEventListener("click", function () {
                selInicio = null;
                selFim = null;
                preview = null;
                sincronizarInputs();
                atualizarLabel();
                render();
            });
        }

        if (btnAplicar) {
            btnAplicar.addEventListener("click", function () {
                fechar();
                var form = document.getElementById("category-filter");
                if (form) {
                    form.requestSubmit();
                } else {
                    button.focus();
                }
            });
        }

        document.addEventListener("click", function (event) {
            if (!panel.hidden && !event.target.closest(".filter-period")) {
                fechar();
            }
        });

        document.addEventListener("keydown", function (event) {
            if (event.key === "Escape" && !panel.hidden) {
                fechar();
                button.focus();
            }
        });

        atualizarLabel();
        render();
    }

    function initialize() {
        initTheme();
        initChecklistEditor();
        initCategoryFilter();
        initPeriodCalendar();
        initEventFields();
        initNotifications();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initialize);
    } else {
        initialize();
    }
})();
