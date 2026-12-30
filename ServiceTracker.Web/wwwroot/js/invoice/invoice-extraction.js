// Al elegir el PDF de la factura, completa el monto y el vencimiento
// para que el usuario los revise antes de guardar.
document.addEventListener("DOMContentLoaded", function () {

    const fileInput = document.querySelector("input[name='OriginalInvoiceFile']");
    const status = document.getElementById("invoiceExtractionStatus");

    if (!fileInput || !status) {
        return;
    }

    const form = fileInput.form;
    const amountInput = form.elements["Invoice.Amount"];
    const dateInput = form.elements["Invoice.Date"];

    let currentRequest = null;

    function showStatus(message, cssClass) {
        status.textContent = message;
        status.className = "form-text " + cssClass;
    }

    // No pisa lo que el usuario haya escrito, solo lo completado por una lectura anterior.
    // Devuelve false si dejó un valor del usuario distinto al de la factura.
    function fill(input, value) {
        if (input.value && input.value !== input.dataset.extractedValue) {
            return !value || input.value === value;
        }

        input.value = value ?? "";
        input.dataset.extractedValue = input.value;

        // Quita el error de "campo obligatorio" que haya quedado de un intento anterior.
        if (input.value) {
            $(input).valid();
        }

        return true;
    }

    fileInput.addEventListener("change", async function () {

        currentRequest?.abort();

        const file = fileInput.files[0];

        fill(amountInput, null);
        fill(dateInput, null);

        if (!file) {
            showStatus("", "");
            return;
        }

        const request = new AbortController();
        currentRequest = request;

        const data = new FormData();
        data.append("file", file);
        data.append(
            "__RequestVerificationToken",
            form.elements["__RequestVerificationToken"].value);

        showStatus("Reading invoice...", "text-muted");

        try {
            const response = await fetch(status.dataset.url, {
                method: "POST",
                body: data,
                signal: request.signal
            });

            const isJson = response.headers
                .get("content-type")?.includes("application/json");

            const result = isJson ? await response.json() : {};

            if (request.signal.aborted) {
                return;
            }

            if (!response.ok || !isJson) {
                showStatus(
                    (result.message ?? "The invoice could not be read.")
                    + " Fill in the amount and date manually.",
                    "text-danger");
                return;
            }

            const amount = result.amount?.toFixed(2);
            const different = [];
            if (!fill(amountInput, amount)) different.push("amount " + amount);
            if (!fill(dateInput, result.dueDate)) different.push("due date " + result.dueDate);

            const missing = [];
            if (result.amount == null) missing.push("amount");
            if (result.dueDate == null) missing.push("due date");

            if (missing.length === 2) {
                showStatus(
                    "Could not find the amount or due date. The PDF may be a scanned image. Fill them in manually.",
                    "text-danger");
            } else if (missing.length > 0) {
                showStatus(
                    "Could not find: " + missing.join(", ") + ". Fill it in manually.",
                    "text-danger");
            } else if (different.length > 0) {
                showStatus(
                    "Your values were kept, but the invoice shows: " + different.join(", ") + ".",
                    "text-danger");
            } else {
                showStatus(
                    "Amount and due date read from the invoice. Review them before saving.",
                    "text-success");
            }
        } catch (error) {
            if (!request.signal.aborted) {
                showStatus(
                    "The invoice could not be read. Fill in the amount and date manually.",
                    "text-danger");
            }
        }
    });
});
