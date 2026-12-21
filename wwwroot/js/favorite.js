document.addEventListener("click", async (event) => {
    const button = event.target.closest(".btn-favorite");
    if (!button) return;

    event.preventDefault();
    const productId = button.dataset.id;

    //Делаем запрос на сервер 
    try {
        const response = await fetch(`/Favorite/Toggle?productId=${productId}`, {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded" }
        });

        if (!response.ok) throw new Error("Ошибка сервера");
        const data = await response.json();

        if (data.requiresLogin) {
            window.location.href = "/Account/Login";
            return;
        }

        //Если мы на странице Избранное
        if (button.classList.contains("btn-remove-favorite")) {
            const card = document.getElementById(`favorite-card-${productId}`);
            if (card) {
                card.style.transition = "opacity 0.3s ease";
                card.style.opacity = "0";
                setTimeout(() => {
                    card.remove();
                    const container = document.getElementById("favorites-container");
                    if (container && container.children.length === 0) {
                        container.innerHTML = '<div class="alert alert-info w-100">У вас пока нет избранных товаров.</div>';
                    }
                }, 300);
            }
        }
        //Если мы на главной странице или странице деталей
        else {
            if (button.innerText.trim() === "❤️") {
                button.innerText = "🤍";
                button.style.color = "#ccc";
            } else {
                button.innerText = "❤️";
                button.style.color = "#dc3545";
            }
        }
    } catch (err) {
        console.error("Ошибка:", err);
    }
});

//Функция для синхронизации сердечек при возврате на главную страницу
async function syncFavorites() {
    const buttons = document.querySelectorAll('.btn-favorite:not(.btn-remove-favorite)');
    if (buttons.length === 0) return;

    try {
        const response = await fetch('/Favorite/GetUserFavorites');
        if (!response.ok) return;
        const favoriteIds = await response.json();

        buttons.forEach(btn => {
            const productId = parseInt(btn.dataset.id);
            if (favoriteIds.includes(productId)) {
                btn.innerText = '❤️';
                btn.style.color = '#dc3545';
            } else {
                btn.innerText = '🤍';
                btn.style.color = '#ccc';
            }
        });
    } catch (err) {
        console.error(err);
    }
}

window.addEventListener('pageshow', syncFavorites);