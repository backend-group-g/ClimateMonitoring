// Set the remaining URLs when your teammates' endpoints are ready.
const modules = [
    { name: 'Outside temperature', unit: '°C', symbol: '☁', color: '#7dd3fc', url: '/api/temperature/outside/latest' },
    { name: 'Inside temperature', unit: '°C', symbol: '⌂', color: '#fbbf24', url: null },
    { name: 'Inside humidity', unit: '%', symbol: '💧', color: '#60a5fa', url: '/api/measurements/inside/humidity' },
    { name: 'Indoor pressure', unit: 'hPa', symbol: '◎', color: '#c4b5fd', url: null }
];

const cards = document.querySelector('#cards');
const refresh = document.querySelector('#refresh');
const updated = document.querySelector('#updated');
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

        
    } catch (error) {
        status(module, module.data ? 'Refresh failed · showing last reading' : 'Unable to retrieve measurement', 'error');
        console.error(module.name, error);
    }
}






async function update() {
    if (busy) return;
    busy = true;
    refresh.disabled = true;
    try {
        await Promise.all(modules.map(load));
        updated.textContent = 'Last refresh attempt: ' + new Date().toLocaleTimeString();
    } finally {
        busy = false;
        refresh.disabled = false;
    }
}

refresh.addEventListener('click', update);
update();
setInterval(update, 10000);
