const btn = document.getElementById("st-backToTop");

window.addEventListener("scroll", () => {
    if (window.scrollY > 300) {
        btn.classList.add("visible");
    } else {
        btn.classList.remove("visible");
    }
});

btn.addEventListener("click", () => {
    window.scrollTo({
        top: 0,
        behavior: "smooth"
    });
});