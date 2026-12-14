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
        }

        options.addEventListener("change", function (event) {
            var target = event.target;
            if (!target || !target.classList ||
                !target.classList.contains("filter-check")) {
                return;
            }

            reorder();
            applySearch();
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

        reorder();
        applySearch();
    }

    function initialize() {
        initTheme();
        initChecklistEditor();
        initCategoryFilter();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initialize);
    } else {
        initialize();
    }
})();
