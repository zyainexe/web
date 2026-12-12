
const seats = document.getElementById("seats");
const message = document.getElementById("seat-message");
const confirmButton = document.getElementById("confirm-seat");

let seatNumber = "";

// Обработка выбора места
seats.addEventListener("change", function (event) {
    seatNumber = event.target.value;

    message.textContent = "Вы выбрали место №" + seatNumber;
    confirmButton.disabled = false;
});

// Получение списка мест с сервера
async function loadSeats() {
    const response = await fetch("/api/seats", {
        cache: "no-store"
    });

    if (!response.ok) {
        throw new Error("Ошибка загрузки мест");
    }

    const list = await response.json();

    for (const seat of list) {
        const input = seats.querySelector(
            'input[value="' + seat.number + '"]'
        );

        input.disabled = seat.isBooked;
        input.checked = false;
    }

    seatNumber = "";
    confirmButton.disabled = true;
    seats.disabled = false;
}

// Бронирование выбранного места
confirmButton.addEventListener("click", async function () {
    const number = seatNumber;

    seats.disabled = true;
    confirmButton.disabled = true;

    try {
        const response = await fetch(
            "/api/seats/" + number + "/book",
            { method: "POST" }
        );

        await loadSeats();

        if (response.ok) {
            message.textContent =
                "Место №" + number + " забронировано.";
        } else if (response.status === 409) {
            message.textContent =
                "Это место уже занято.";
        } else {
            message.textContent =
                "Сервер отклонил запрос.";
        }
    } catch {
        message.textContent =
            "Не удалось проверить бронирование. Обновите страницу.";
    }
});

// Загрузка мест при открытии страницы
loadSeats().catch(function () {
    message.textContent =
        "Не удалось загрузить места. Обновите страницу.";
});
