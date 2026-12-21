document.addEventListener("click", async (event) => {
    // добавление в корзину
    const addButton = event.target.closest(".btn-add-to-cart");
    if (addButton) {
        event.preventDefault();

        const productId = addButton.dataset.id;
        const name = addButton.dataset.name;
        const price = addButton.dataset.price;

        const body = new URLSearchParams({ productId, name, price });

        try {
            const response = await fetch("/Cart/Add", {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body
            });

            if (!response.ok) throw new Error("Ошибка запроса");
            const data = await response.json();

            if (data.requiresLogin) {
                window.location.href = "/Account/Login";
                return;
            }

            const badge = document.getElementById("cart-count");
            if (badge) badge.textContent = data.totalQuantity;

            addButton.textContent = "✓ Добавлено";
            addButton.disabled = true;
            setTimeout(() => {
                addButton.textContent = "В корзину";
                addButton.disabled = false;
            }, 1000);
        } catch (err) {
            console.error(err);
            alert("Не удалось добавить товар в корзину");
        }
        return;
    }

    //удаление из корзины
    const removeButton = event.target.closest(".btn-remove-from-cart");
    if (removeButton) {
        event.preventDefault();
        const cartItemId = removeButton.dataset.id;
        const row = document.getElementById(`cart-row-${cartItemId}`);

        
        const tokenElement = document.querySelector('input[name="__RequestVerificationToken"]');
        const token = tokenElement ? tokenElement.value : '';

        try {
            // запрос с заголовком RequestVerificationToken
            const response = await fetch(`/Cart/Remove?cartItemId=${cartItemId}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded",
                    "RequestVerificationToken": token //передаем токен
                }
            });

            if (!response.ok) {
                throw new Error(`Ошибка сервера: ${response.status}`);
            }

            const data = await response.json();

            if (data.success) {
                const badge = document.getElementById("cart-count");
                if (badge) badge.textContent = data.totalQuantity;

                if (row) {
                    //Плавное исчезновение строки
                    row.style.transition = "opacity 0.2s ease";
                    row.style.opacity = "0";
                    setTimeout(() => {
                        row.remove();

                        // Если удалили последний товар, перезагружаем страницу, 
                        // чтобы показать сообщение "Корзина пуста"
                        const table = document.querySelector("table");
                        if (table && table.querySelectorAll("tbody tr").length === 0) {
                            window.location.reload();
                        }
                    }, 200);
                }
            } else {
                console.error("Сервер вернул success: false", data);
            }
        } catch (err) {
            console.error("Ошибка при удалении:", err);
            alert("Не удалось удалить товар из корзины. Проверьте консоль (F12).");
        }
    }
});