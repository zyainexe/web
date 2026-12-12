const seats = document.getElementById("seats");
const message = document.getElementById("seat-message");
const confirmButton = document.getElementById("confirm-seat");

let seatNumber = "";

seats.addEventListener("change", function (event) {
    seatNumber = event.target.value;
    message.textContent = "Вы выбрали место №" + seatNumber;
    confirmButton.disabled = false;
});

confirmButton.addEventListener("click", function () {
    message.textContent = "Вы подтвердили место №" + seatNumber;
});