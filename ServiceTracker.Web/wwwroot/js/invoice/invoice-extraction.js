// Carga de una factura en tres pasos: subir el PDF, esperar la lectura
// y revisar los datos antes de guardar.
document.addEventListener("DOMContentLoaded", function () {

    const form = document.getElementById("createInvoiceForm");

    if (!form) {
        return;
    }

    const steps = {
        upload: document.getElementById("uploadStep"),
        processing: document.getElementById("processingStep"),
        review: document.getElementById("reviewStep")
    };

    const fileInput = document.getElementById("originalInvoiceInput");
    const uploadError = document.getElementById("uploadError");
    const status = document.getElementById("extractionStatus");
    const statusMessage = document.getElementById("extractionMessage");
    const retryButton = document.getElementById("retryExtraction");
    const selectedFile = document.getElementById("selectedFile");
    const selectedFileLink = document.getElementById("selectedFileLink");
    const amountInput = form.elements["Invoice.Amount"];
    const dateInput = form.elements["Invoice.Date"];

    // Después de un error del servidor los datos ya están cargados: solo falta el archivo.
    const isRetry = form.dataset.hasErrors === "true";

    let currentRequest = null;
    let fileUrl = null;

    function markStep(name) {
        document.querySelectorAll("[data-step-label]").forEach(function (label) {
            const isCurrent = label.dataset.stepLabel === name;
            label.classList.toggle("active", isCurrent);
            label.toggleAttribute("aria-current", isCurrent);
        });
    }

    function showStep(name) {
        Object.entries(steps).forEach(function ([key, element]) {
            element.classList.toggle("d-none", key !== name);
        });

        markStep(name);
    }

    function setFields(amount, date) {
        amountInput.value = amount ?? "";
        dateInput.value = date ?? "";
    }

    function showReview(message, cssClass, canRetry = false) {
        const file = fileInput.files[0];

        URL.revokeObjectURL(fileUrl);
        fileUrl = URL.createObjectURL(file);
        selectedFileLink.href = fileUrl;
        selectedFileLink.textContent = file.name;
        selectedFile.classList.remove("d-none");

        statusMessage.textContent = message;
        retryButton.classList.toggle("d-none", !canRetry);
        status.className = "alert " + cssClass;

        showStep("review");
    }

    function backToUpload(message) {
        fileInput.value = "";
        uploadError.textContent = message;
        showStep("upload");
    }

    function showResult(result) {
        setFields(result.amount?.toFixed(2), result.dueDate);

        const missing = [];
        if (result.amount == null) missing.push("amount");
        if (result.dueDate == null) missing.push("due date");

        if (missing.length === 0) {
            showReview("Check that the data is correct before saving.", "alert-success");
        } else if (missing.length === 1) {
            showReview(
                "Could not find the " + missing[0] + ". Fill it in manually.",
                "alert-warning");
        } else {
            showReview(
                "Could not find the amount or due date. The PDF may be a scanned image. Fill them in manually.",
                "alert-warning");
        }
    }

    async function extract(file) {
        const request = new AbortController();
        currentRequest = request;

        const data = new FormData();
        data.append("file", file);
        data.append(
            "__RequestVerificationToken",
            form.elements["__RequestVerificationToken"].value);

        uploadError.textContent = "";
        setFields();
        showStep("processing");

        let response = null;
        let result = null;

        try {
            response = await fetch(form.dataset.extractUrl, {
                method: "POST",
                body: data,
                signal: request.signal
            });
            result = await response.json();
        } catch (error) {
            // Sin conexión o respuesta que no es JSON: result queda en null.
        }

        if (request.signal.aborted) {
            return;
        }

        if (response?.ok && result) {
            showResult(result);
        } else if (response?.status === 400 && result?.message) {
            // El archivo no sirve: hay que elegir otro.
            backToUpload(result.message);
        } else {
            showReview(
                (result?.message ?? "The invoice could not be read.")
                + " Fill in the amount and due date manually.",
                "alert-warning",
                true);
        }
    }

    fileInput.addEventListener("change", function () {
        const file = fileInput.files[0];

        if (file && !isRetry) {
            extract(file);
        }
    });

    document.getElementById("skipExtraction").addEventListener("click", function () {
        currentRequest?.abort();
        showReview("Fill in the amount and due date.", "alert-info");
    });

    retryButton.addEventListener("click", function () {
        extract(fileInput.files[0]);
    });

    document.getElementById("changeFile").addEventListener("click", function () {
        backToUpload("");
    });

    markStep(isRetry ? "review" : "upload");
});
