document.addEventListener("DOMContentLoaded", () => {
    loadNotifications();

    const markReadBtn = document.getElementById("mark-all-read");
    if (markReadBtn)
    {
        markReadBtn.addEventListener("click", async () => {
        try
        {
            await fetch("/Notifications/MarkAllRead", { method: "POST" });

        //Сбрасываем бейдж
        const badge = document.getElementById("notif-badge");
        if (badge)
        {
            badge.style.display = "none";
            badge.textContent = "0";
        }

        loadNotifications();
    } catch (err) {
        console.error("Ошибка при прочтении уведомлений", err);
    }
});
    }
});

async function loadNotifications()
{
    const badge = document.getElementById("notif-badge");
    const list = document.getElementById("notif-list");

    if (!badge || !list) return;

    try
    {
        const response = await fetch("/Notifications/GetMyNotifications");
        if (!response.ok) throw new Error("Ошибка сервера");

        const data = await response.json();

        //Обновляем счетчик
        if (data.count > 0)
        {
            badge.textContent = data.count > 9 ? "9+" : data.count;
            badge.style.display = "inline-block";
        }
        else
        {
            badge.style.display = "none";
        }

        if (!data.items || data.items.length === 0)
        {
            list.innerHTML = '<li class="px-3 py-3 text-center text-muted">Нет уведомлений</li>';
            return;
        }

        
        let html = "";
        data.items.forEach(n => {
        const readClass = n.isRead ? 'text-muted' : 'fw-bold bg-light';

        html += `<li class= "border-bottom">`;
html += `  <a href = "${n.link}" class= "dropdown-item py-2 ${readClass}">`;
html += `    <div class= "small text-wrap" >${ n.message}</ div>`;
html += `    <div class= "text-end text-secondary" style = "font-size: 0.75rem;" >${ n.time}</ div>`;
html += `  </ a>`;
html += `</ li>`;
        });


list.innerHTML = html;

    } catch (err) {
    console.error("Ошибка загрузки уведомлений:", err);
    list.innerHTML = '<li class="px-3 py-3 text-center text-danger">Не удалось загрузить уведомления</li>';
}
}