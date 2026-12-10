// Keeps the selected quantity between 1 and the number of items left.
document.querySelectorAll(".jatak-quantity-input").forEach(function (input) {
    input.addEventListener("change", function () {
        const min = parseInt(input.min);
        const max = parseInt(input.max);
        let value = parseInt(input.value);

        if (isNaN(value) || value < min) {
            value = min;
        } else if (value > max) {
            value = max;
        }

        input.value = value;
    });
});

// Shows a confirmation popup before the reservation is sent.
const confirmModalElement = document.getElementById("reservationConfirmModal");

if (confirmModalElement) {
    const confirmModal = new bootstrap.Modal(confirmModalElement);
    let selectedForm = null;
    let offerModalElement = null;

    document.querySelectorAll(".jatak-reservation-form").forEach(function (form) {
        form.addEventListener("submit", function (event) {

            // Lets the server show the login popup if the user is not logged in.
            if (form.dataset.loggedIn !== "true") {
                return;
            }

            // Stops the form from being sent right away.
            event.preventDefault();

            selectedForm = form;
            offerModalElement = form.closest(".modal");

            const quantity = parseInt(form.querySelector(".jatak-quantity-input").value);
            const price = parseFloat(form.dataset.price);
            const totalPrice = price * quantity;

            document.getElementById("confirm-product-name").textContent = form.dataset.productName;
            document.getElementById("confirm-quantity").textContent = quantity;
            document.getElementById("confirm-price").textContent = formatPrice(price);
            document.getElementById("confirm-total-price").textContent = formatPrice(totalPrice);

            // Opens the confirmation popup when the offer popup is fully closed.
            offerModalElement.addEventListener("hidden.bs.modal", function () {
                confirmModal.show();
            }, { once: true });

            bootstrap.Modal.getInstance(offerModalElement).hide();
        });
    });

    // Sends the reservation when the customer confirms.
    document.getElementById("confirm-reservation-button").addEventListener("click", function () {
        selectedForm.submit();
    });

    // Goes back to the offer when the customer cancels.
    document.getElementById("confirm-cancel-button").addEventListener("click", function () {
        confirmModalElement.addEventListener("hidden.bs.modal", function () {
            bootstrap.Modal.getInstance(offerModalElement).show();
        }, { once: true });

        confirmModal.hide();
    });
}

// Formats a number as a Danish price, e.g. 120,00 kr.
function formatPrice(amount) {
    return amount.toLocaleString("da-DK", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    }) + " kr.";
}

// Automatically opens the success or login-required popup when the page loads.
document.addEventListener("DOMContentLoaded", function () {

    var successModal = document.getElementById("reservationSuccessModal");

    if (successModal) {
        var modal = new bootstrap.Modal(successModal);
        modal.show();
    }

    var loginRequiredModal = document.getElementById("loginRequiredModal");

    if (loginRequiredModal) {
        var modal = new bootstrap.Modal(loginRequiredModal);
        modal.show();
    }

});

// Switches between active and completed reservations.
const reservationTabs = document.querySelectorAll(".reservation-tab");

if (reservationTabs.length > 0) {
    reservationTabs.forEach(function (tab, index) {
        tab.addEventListener("click", function () {
            reservationTabs.forEach(function (button) {
                button.classList.remove("active");
            });

            tab.classList.add("active");

            document.getElementById("active-reservations").style.display =
                index === 0 ? "grid" : "none";

            document.getElementById("completed-reservations").style.display =
                index === 1 ? "grid" : "none";
        });
    });
}

// Opens the details of the selected reservation.
document.querySelectorAll(".reservation-card").forEach(function (item) {
    item.addEventListener("click", async function () {
        const reservationId = item.dataset.reservationId;
        const modalBody = document.getElementById("reservation-details-body");

        const response = await fetch("/MineReservationer/" + reservationId);

        if (response.ok) {
            modalBody.innerHTML = await response.text();
        } else {
            modalBody.innerHTML = "<p>Reservationen kunne ikke hentes.</p>";
        }

        const modalElement = document.getElementById("reservation-details-modal");
        bootstrap.Modal.getOrCreateInstance(modalElement).show();
    });
});

// Scrolls the offers carousel left or right by 4 cards.
function scrollOffers(button, direction) {
    const section = button.closest(".offer-section");
    const carousel = section.querySelector(".offers-carousel");
    const card = carousel.querySelector(".offer-card");

    if (!card) return;

    const gap = 16;
    const scrollAmount = (card.offsetWidth + gap) * 4;

    carousel.scrollBy({
        left: direction * scrollAmount,
        behavior: "smooth"
    });
}