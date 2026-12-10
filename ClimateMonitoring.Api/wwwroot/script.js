// Set the remaining URLs when your teammates' endpoints are ready.
const modules = [
    { name: 'Outside temperature', unit: '°C', symbol: '☁', color: '#7dd3fc', url: '/api/temperature/outside/latest' },
    { name: 'Inside temperature', unit: '°C', symbol: '⌂', color: '#fbbf24', url: null },
    { name: 'Indoor humidity', unit: '%', symbol: '♧', color: '#60a5fa', url: null },
    { name: 'Indoor pressure', unit: 'hPa', symbol: '◎', color: '#c4b5fd', url: null }
];
const history = new Map();
const cards = document.querySelector('#cards');
const readings = document.querySelector('#readings');
const refresh = document.querySelector('#refresh');
const updated = document.querySelector('#updated');
const chart = document.querySelector('#chart');
let busy = false;

for (const module of modules) {
    const card = document.createElement('article');
    card.className = 'card';
    card.style.setProperty('--accent', module.color);
    card.innerHTML = '<div class="symbol" aria-hidden="true"></div><h2></h2><div class="value"><span class="number">--</span> <span class="unit"></span></div><p class="status"></p>';
    card.querySelector('.symbol').textContent = module.symbol;
    card.querySelector('h2').textContent = module.name;
    card.querySelector('.unit').textContent = module.unit;
    module.card = card;
    cards.append(card);
}

function status(module, message, type = '') {
    const element = module.card.querySelector('.status');
    element.textContent = message;
    element.className = 'status ' + type;
}

async function load(module) {
    if (!module.url) {
        status(module, 'Awaiting integration');
        return;
    }

    try {
        const response = await fetch(module.url, {
            cache: 'no-store',
            signal: AbortSignal.timeout(8000)
        });

        if (response.status === 404) {
            module.data = null;
            module.card.querySelector('.number').textContent = '--';
            status(module, 'No measurement available');
            return;
        }
        if (!response.ok) throw new Error(`HTTP ${response.status}`);

        const data = await response.json();
        if (typeof data.value !== 'number' ||
            !Number.isFinite(data.value) ||
            !Number.isFinite(Date.parse(data.timestamp))) {
            throw new Error('Invalid response');
        }

        module.data = data;
        module.card.querySelector('.number').textContent = data.value.toFixed(1);
        status(module, '● Received · ' + new Date(data.timestamp).toLocaleTimeString(), 'ok');

        if (module === modules[0]) {
            const time = Date.parse(data.timestamp);
            history.set(`${data.deviceId}|${time}`, { time, value: data.value });
            if (history.size > 100) history.delete(history.keys().next().value);
        }
    } catch (error) {
        status(module, module.data ? 'Refresh failed · showing last reading' : 'Unable to retrieve measurement', 'error');
        console.error(module.name, error);
    }
}

function drawTable() {
    readings.replaceChildren();
    for (const module of modules) {
        if (!module.data) continue;
        const data = module.data;
        const row = readings.insertRow();
        for (const value of [
            data.deviceId,
            `${data.value} ${data.unit ?? module.unit}`,
            data.location,
            new Date(data.timestamp).toLocaleString()
        ]) {
            row.insertCell().textContent = value ?? '--';
        }
    }

    if (!readings.rows.length) {
        const cell = readings.insertRow().insertCell();
        cell.colSpan = 4;
        cell.textContent = 'No readings available';
    }
}

function svg(tag, attributes, text) {
    const element = document.createElementNS('http://www.w3.org/2000/svg', tag);
    for (const [key, value] of Object.entries(attributes)) {
        element.setAttribute(key, value);
    }
    if (text !== undefined) element.textContent = text;
    chart.append(element);
    return element;
}

function drawChart() {
    chart.replaceChildren();
    const points = [...history.values()].sort((a, b) => a.time - b.time);
    const note = document.querySelector('#chart-note');

    if (!points.length) {
        note.textContent = 'Waiting for the first measurement.';
        return;
    }

    note.textContent = points.length === 1
        ? 'Waiting for more unique measurements.'
        : `${points.length} unique measurements`;

    const min = Math.min(...points.map(point => point.value)) - 1;
    const max = Math.max(...points.map(point => point.value)) + 1;
    const x = point => 55 +
        (point.time - points[0].time) /
        Math.max(1, points.at(-1).time - points[0].time) * 620;
    const y = point => 185 - (point.value - min) / (max - min) * 160;

    for (let i = 0; i < 5; i++) {
        const value = min + (max - min) * i / 4;
        const yy = y({ value });
        svg('line', {
            x1: 55, x2: 675, y1: yy, y2: yy,
            stroke: '#29364b', 'stroke-dasharray': '4 4'
        });
        svg('text', {
            x: 5, y: yy + 4, fill: '#a3b2c7', 'font-size': 11
        }, value.toFixed(1) + '°C');
    }

    svg('polyline', {
        points: points.map(point => `${x(point)},${y(point)}`).join(' '),
        fill: 'none', stroke: '#7dd3fc', 'stroke-width': 2
    });
    for (const point of points) {
        svg('circle', { cx: x(point), cy: y(point), r: 3, fill: '#7dd3fc' });
    }
    svg('text', {
        x: 55, y: 210, fill: '#a3b2c7', 'font-size': 11
    }, new Date(points[0].time).toLocaleTimeString());

    if (points.length > 1) {
        svg('text', {
            x: 675, y: 210, 'text-anchor': 'end',
            fill: '#a3b2c7', 'font-size': 11
        }, new Date(points.at(-1).time).toLocaleTimeString());
    }
}

async function update() {
    if (busy) return;
    busy = true;
    refresh.disabled = true;
    try {
        await Promise.all(modules.map(load));
        drawTable();
        drawChart();
        updated.textContent = 'Last refresh attempt: ' + new Date().toLocaleTimeString();
    } finally {
        busy = false;
        refresh.disabled = false;
    }
}

refresh.addEventListener('click', update);
update();
setInterval(update, 10000);
