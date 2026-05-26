/* =========================================
            FILE PREVIEW
========================================= */

function setupFilePreview(
    inputId,
    previewId,
    pdfId,
    imageId,
    fileNameId
) {

    const input =
        document.getElementById(inputId);

    const preview =
        document.getElementById(previewId);

    const pdfPreview =
        document.getElementById(pdfId);

    const imagePreview =
        document.getElementById(imageId);

    const fileName =
        document.getElementById(fileNameId);

    if (!input) return;

    input.addEventListener('change', function () {

        const file = this.files[0];

        if (!file) {

            preview.classList.add('d-none');

            return;
        }

        const fileURL =
            URL.createObjectURL(file);

        fileName.textContent =
            file.name;

        preview.classList.remove('d-none');

        // RESET
        pdfPreview.classList.add('d-none');
        imagePreview.classList.add('d-none');

        // PDF
        if (file.type === 'application/pdf') {

            pdfPreview.src = fileURL;

            pdfPreview.classList.remove('d-none');
        }

        // IMAGE
        else if (file.type.startsWith('image/')) {

            imagePreview.src = fileURL;

            imagePreview.classList.remove('d-none');
        }
    });
}