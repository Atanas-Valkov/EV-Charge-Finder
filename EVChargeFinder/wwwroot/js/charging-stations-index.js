const stations = JSON.parse(
    document.getElementById('stationsData').textContent
);

const mapElement = document.getElementById('stationsMap');

const mapboxToken = mapElement.dataset.mapboxToken;

const map = L.map('stationsMap')
    .setView(
        [
            42.7339,
            25.4858
        ],
        7
    );

L.tileLayer(
    `https://api.mapbox.com/styles/v1/mapbox/dark-v11/tiles/512/{z}/{x}/{y}?access_token=${mapboxToken}`,
    {
        tileSize: 512,
        zoomOffset: -1,
        maxZoom: 22,
        attribution: '© Mapbox © OpenStreetMap'
    })
    .addTo(map);


const locateButton = document.getElementById('locateUserButton');

let userLocationMarker = null;

locateButton.addEventListener('click', function () {

    navigator.geolocation.getCurrentPosition(
        function (position) {

            const userLatitude = position.coords.latitude;
            const userLongitude = position.coords.longitude;

            if (userLocationMarker === null) {

                userLocationMarker = L.marker([
                    userLatitude,
                    userLongitude
                ])
                .addTo(map)
                .bindPopup('Your location');
            }
            else {

                userLocationMarker.setLatLng([
                    userLatitude,
                    userLongitude
                ]);
            }

            map.flyTo(
                [
                    userLatitude,
                    userLongitude
                ],
                14
            );

            userLocationMarker.openPopup();
        },
        function (error) {

            console.log(error);
        }
    );
});


stations.forEach(station => {

    let pinColor = "#6c757d";

    if (station.ChargingType === "AC") {
        pinColor = "#2ecc71";
    }
    else if (station.ChargingType === "DC") {
        pinColor = "#f59e0b";
    }
    else if (station.ChargingType === "AC/DC") {
        pinColor = "#0d6efd";
    }

    const powerValue = Number(station.MaxPowerKw);

    const displayPower =
        Number.isInteger(powerValue)
            ? powerValue.toString()
            : powerValue.toFixed(1);

    const typeFontSize =
        station.ChargingType === "AC/DC"
            ? 11
            : 13;

    const chargingTypeText =
        station.ChargingType === "AC/DC"
            ? `
                <tspan x="30" y="50">AC</tspan>
                <tspan x="30" y="61">DC</tspan>
              `
            : `
                <tspan x="30" y="56">
                    ${station.ChargingType}
                </tspan>
              `;

    const stationIcon = L.divIcon({
    className: 'charging-station-marker',
    iconSize: [44, 60],
    iconAnchor: [22, 58],


        html: `
            <svg
              width="44"
    height="60"
    viewBox="0 0 60 82"
    xmlns="http://www.w3.org/2000/svg">

                <defs>
                    <filter
                        id="pinShadow-${station.Id}"
                        x="-40%"
                        y="-30%"
                        width="180%"
                        height="190%">

                     <feDropShadow
    dx="1"
    dy="2"
    stdDeviation="1.5"
    flood-color="#000000"
    flood-opacity="0.25"/>
                    </filter>
                </defs>

                <path
    d="
        M 30 2
        C 14 2, 4 13, 4 28
        C 4 40, 10 48, 16 56
        L 30 79
        L 44 56
        C 50 48, 56 40, 56 28
        C 56 13, 46 2, 30 2
        Z
    "
    fill="#607789"
    stroke="#a9bec9"
    stroke-width="1.5"
    filter="url(#pinShadow-${station.Id})"
/>

                <circle
                    cx="30"
                    cy="27"
                    r="22"
                    fill="${pinColor}"
                />

                <circle
                    cx="30"
                    cy="27"
                    r="16"
                    fill="#eeeeea"
                />

                <text
                    x="30"
                    y="24"
                    text-anchor="middle"
                    dominant-baseline="middle"
                    font-size="12"
                    font-weight="900"
                    fill="#202020">

                    ${displayPower}

                </text>

                <text
                    x="30"
                    y="35"
                    text-anchor="middle"
                    dominant-baseline="middle"
                    font-size="7"
                    font-weight="800"
                    fill="#333333">

                    kW

                </text>

                <text
                    x="30"
                    text-anchor="middle"
                    dominant-baseline="middle"
                    font-size="${typeFontSize}"
                    font-weight="900"
                    fill="#ffffff">

                    ${chargingTypeText}

                </text>

            </svg>
        `,

        iconSize: [60, 82],
        iconAnchor: [30, 79],
        popupAnchor: [0, -76]
    });

    const marker = L.marker(
        [
            station.Latitude,
            station.Longitude
        ],
        {
            icon: stationIcon
        }
    );

    marker.addTo(map);

    
const popupContent = document.createElement("div");
popupContent.style.minWidth = "210px";

const stationTitle = document.createElement("strong");
stationTitle.style.fontSize = "14px";
stationTitle.style.color = "#172033";
stationTitle.textContent = station.Name ?? "";

const operatorElement = document.createElement("span");
operatorElement.style.color = "#64748b";
operatorElement.style.fontSize = "12px";
operatorElement.textContent = station.Operator ?? "";

const cityElement = document.createElement("span");
cityElement.textContent = station.City ?? "";

const addressElement = document.createElement("span");
addressElement.textContent = station.Address ?? "";

const chargingDetails = document.createElement("strong");
chargingDetails.textContent =
    `${station.ChargingType} · ${displayPower} kW`;

const detailsLink = document.createElement("a");
detailsLink.href =
    `/ChargingStations/Details/${encodeURIComponent(station.Id)}`;
detailsLink.textContent = "View details";

popupContent.append(
    stationTitle,
    document.createElement("br"),
    operatorElement,
    document.createElement("br"),
    document.createElement("br"),
    cityElement,
    document.createElement("br"),
    addressElement,
    document.createElement("br"),
    document.createElement("br"),
    chargingDetails,
    document.createElement("br"),
    document.createElement("br"),
    detailsLink
);

marker.bindPopup(popupContent);


});
