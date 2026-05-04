document.addEventListener("DOMContentLoaded", () => {
	const filterInput = document.getElementById("cityFilter");
	const table = document.getElementById("citiesTable");
	const status = document.getElementById("filterStatus");

	if (filterInput && table) {
		const rows = Array.from(table.querySelectorAll("tbody tr"));

		const applyFilter = () => {
			const query = filterInput.value.trim().toLowerCase();
			let visibleRows = 0;

			rows.forEach((row) => {
				const cityCell = row.querySelector("th");
				const city = cityCell ? cityCell.textContent.toLowerCase() : "";
				const visible = city.includes(query);
				row.style.display = visible ? "" : "none";
				if (visible) {
					visibleRows += 1;
				}
			});

			if (status) {
				status.textContent = `Resultats visibles: ${visibleRows}`;
			}
		};

		filterInput.addEventListener("input", applyFilter);
		applyFilter();
	}

	const animatedCards = document.querySelectorAll(".stat-card, .panel-card");
	animatedCards.forEach((card, index) => {
		card.style.opacity = "0";
		card.style.transform = "translateY(10px)";
		card.style.transition = "all 320ms ease";
		setTimeout(() => {
			card.style.opacity = "1";
			card.style.transform = "translateY(0)";
		}, 60 * index);
	});
});
