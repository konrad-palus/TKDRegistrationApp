const fileInput = document.querySelector("#PosterFile");
const previewContainer = document.querySelector(".preview-container");

fileInput.addEventListener("change", function (event) {
    const files = event.target.files;

    for (let i = 0; i < files.length; i++) {
        const file = files[i];
        const img = document.createElement("img");
        img.classList.add("preview-thumbnail");
        img.file = file;
        $("#imagesContainer").empty();
        previewContainer.appendChild(img);

        const reader = new FileReader();
        reader.onload = (function (aImg) {
            return function (e) {
                aImg.src = e.target.result;
            };
        })(img);
        reader.readAsDataURL(file);
    }
});

