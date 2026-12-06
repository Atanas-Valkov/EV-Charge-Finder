
document.addEventListener("DOMContentLoaded", () => {
    const brandElement = document.getElementById("carBrand");
    const modelElement = document.getElementById("carModel");
    const modificationElement = document.getElementById("carModification");

    if (!brandElement || !modelElement || !modificationElement ||
        typeof TomSelect === "undefined") {
        return;
    }

    const selectedModel = modelElement.dataset.selectedModel || "";
    const selectedSpecificationId =
        modificationElement.dataset.selectedSpecificationId || "";

    const brandSelect = brandElement.tomselect
        ?? new TomSelect(brandElement, {
            create: false,
            maxItems: 1
        });

    const modelSelect = modelElement.tomselect
        ?? new TomSelect(modelElement, {
            create: false,
            maxItems: 1,
            placeholder: "Select Model"
        });

    const modificationSelect = modificationElement.tomselect
        ?? new TomSelect(modificationElement, {
            create: false,
            maxItems: 1,
            placeholder: "Select Modification"
        });

  
const yearElement = document.getElementById("carYear");

if (yearElement) {
    const yearSelect = yearElement.tomselect
        ?? new TomSelect(yearElement, {
            create: false,
            maxItems: 1,
            placeholder: "Select Year"
        });

    yearSelect.on("change", () => {
        const yearError = document.querySelector(
            '[data-valmsg-for="InputModel.Year"]'
        );

        if (yearError) {
            yearError.textContent = "";

            yearError.classList.remove("field-validation-error");
            yearError.classList.add("field-validation-valid");
        }

        yearElement.classList.remove(
            "input-validation-error",
            "is-invalid"
        );

        yearSelect.wrapper.classList.remove(
            "input-validation-error",
            "is-invalid"
        );

        yearSelect.control.classList.remove(
            "input-validation-error",
            "is-invalid"
        );
    });
}


    modelSelect.disable();
    modificationSelect.disable();

    let modelsRequestId = 0;
    let modificationsRequestId = 0;

    function resetModifications() {
        modificationsRequestId++;

        modificationSelect.clear(true);
        modificationSelect.clearOptions();
        modificationSelect.disable();
    }

    async function loadModels(
        brand,
        restoreModel = "",
        restoreSpecificationId = ""
    ) {
        const requestId = ++modelsRequestId;

        modelSelect.clear(true);
        modelSelect.clearOptions();
        modelSelect.disable();

        resetModifications();

        if (!brand) {
            return;
        }

        const url = new URL(
            brandElement.dataset.modelsUrl,
            window.location.origin
        );

        url.searchParams.set("brand", brand);

        try {
            const response = await fetch(url);

            if (!response.ok) {
                throw new Error(`HTTP ${response.status}`);
            }

            const models = await response.json();

            if (requestId !== modelsRequestId) {
                return;
            }

            modelSelect.addOptions(
                models.map(model => ({
                    value: model,
                    text: model
                }))
            );

            modelSelect.refreshOptions(false);

            if (models.length > 0) {
                modelSelect.enable();
            }

            if (restoreModel && models.includes(restoreModel)) {
                modelSelect.setValue(restoreModel, true);

                await loadModifications(
                    restoreModel,
                    restoreSpecificationId
                );
            }
        }
        catch (error) {
            if (requestId === modelsRequestId) {
                console.error("Failed to load models:", error);
            }
        }
    }

    async function loadModifications(
        model,
        restoreSpecificationId = ""
    ) {
        resetModifications();

        const brand = brandSelect.getValue();
        const requestId = modificationsRequestId;

        if (!brand || !model) {
            return;
        }

        const url = new URL(
            modelElement.dataset.modificationsUrl,
            window.location.origin
        );

        url.searchParams.set("brand", brand);
        url.searchParams.set("model", model);

        try {
            const response = await fetch(url);

            if (!response.ok) {
                throw new Error(`HTTP ${response.status}`);
            }

            const modifications = await response.json();

            if (requestId !== modificationsRequestId) {
                return;
            }

      modificationSelect.addOptions(
    modifications.map(item => {
        const productionPeriod = item.productionEndYear !== null &&
                                 item.productionEndYear !== undefined
            ? `${item.productionStartYear} - ${item.productionEndYear}`
            : `${item.productionStartYear} - End year unknown`;

        return {
            value: String(item.carSpecificationId),
            text: `${item.modification} (${productionPeriod})`
        };
    })
);

            modificationSelect.refreshOptions(false);

            if (modifications.length > 0) {
                modificationSelect.enable();
            }

            const selectedSpecificationExists =
                modifications.some(item =>
                    String(item.carSpecificationId) === restoreSpecificationId
                );

            if (restoreSpecificationId && selectedSpecificationExists) {
                modificationSelect.setValue(
                    restoreSpecificationId,
                    true
                );
            }
        }
        catch (error) {
            if (requestId === modificationsRequestId) {
                console.error("Failed to load modifications:", error);
            }
        }
    }

    brandSelect.on("change", brand => {
        loadModels(brand);
    });

    modelSelect.on("change", model => {
        loadModifications(model);
    });

    const currentBrand = brandSelect.getValue();

    if (currentBrand) {
        loadModels(
            currentBrand,
            selectedModel,
            selectedSpecificationId
        );
    }
});
