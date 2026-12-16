document.addEventListener("click", async function (event) {
    const button = event.target.closest(".favorite-toggle-btn");

    if (!button || button.disabled) {
        return;
    }

    const stationId = button.dataset.stationId;
    const isFavorite = button.classList.contains("is-favorite");

    const token = document.querySelector(
        '#favorite-antiforgery input[name="__RequestVerificationToken"]'
    );

    if (!stationId || !token) {
        console.error("Missing station ID or anti-forgery token.");
        return;
    }

    const action = isFavorite ? "Remove" : "Add";

    const url = `/FavoriteStations/${action}`;

    const formData = new URLSearchParams();

    formData.append("chargingStationId", stationId);

    formData.append(
        "__RequestVerificationToken",
        token.value
    );

    button.disabled = true;

    try {
        const response = await fetch(url, {
            method: "POST",
            body: formData
        });

        if (!response.ok || response.redirected) {
            throw new Error("Favorite station request failed.");
        }

        const result = await response.json();

        if (!result.success) {
            throw new Error("Favorite station could not be updated.");
        }

        const newFavoriteState = !isFavorite;

        button.classList.toggle(
            "is-favorite",
            newFavoriteState
        );

        const icon = button.querySelector("i");

        if (icon) {
            icon.classList.toggle(
                "bi-heart-fill",
                newFavoriteState
            );

            icon.classList.toggle(
                "bi-heart",
                !newFavoriteState
            );
        }

        const label = newFavoriteState
            ? "Remove from favorites"
            : "Add to favorites";

        button.setAttribute(
            "aria-pressed",
            String(newFavoriteState)
        );

        button.setAttribute("aria-label", label);
        button.title = label;

        const favoriteCard = button.closest(
            ".favorite-station-card"
        );

        if (favoriteCard && !newFavoriteState) {
            favoriteCard.remove();

            const remainingStations = document.querySelectorAll(
                ".favorite-station-card"
            ).length;

            const counter = document.querySelector(
                "#favorite-stations-count"
            );

            if (counter) {
                counter.textContent = `${remainingStations} stations`;
            }

            if (remainingStations === 0) {
                window.location.reload();
            }
        }
    }
    catch (error) {
        console.error(error);

        alert("Unable to update favorite station. Please try again.");
    }
    finally {
        button.disabled = false;
    }
});