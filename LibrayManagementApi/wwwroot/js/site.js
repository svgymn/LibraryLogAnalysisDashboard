// Log Paneli – arayüz davranışları.
// Bütün kişisel tercihler bu tarayıcıda (localStorage) saklanır; sunucuya ya da veritabanına yazılmaz.
(function () {
    var root = document.documentElement;

    // ------------------------------------------------------------------
    // Tercihler
    // ------------------------------------------------------------------
    var DEFAULTS = { theme: 'system', accent: 'blue', notify: true, sound: false };

    function loadPrefs() {
        var stored = {};
        try { stored = JSON.parse(localStorage.getItem('panelPrefs') || '{}'); } catch (e) { }
        return Object.assign({}, DEFAULTS, stored);
    }

    function savePrefs(prefs) {
        try { localStorage.setItem('panelPrefs', JSON.stringify(prefs)); } catch (e) { }
    }

    function getNumber(key) {
        try { var v = localStorage.getItem(key); return v === null ? null : parseInt(v, 10) || 0; } catch (e) { return null; }
    }

    function setNumber(key, value) {
        try { localStorage.setItem(key, String(value)); } catch (e) { }
    }

    var prefs = loadPrefs();
    var systemDark = window.matchMedia ? window.matchMedia('(prefers-color-scheme: dark)') : null;

    function applyTheme() {
        var dark = prefs.theme === 'dark' || (prefs.theme === 'system' && systemDark && systemDark.matches);
        root.setAttribute('data-bs-theme', dark ? 'dark' : 'light');
    }

    function applyAccent() {
        if (prefs.accent && prefs.accent !== 'blue') root.setAttribute('data-accent', prefs.accent);
        else root.removeAttribute('data-accent');
    }

    applyTheme();
    applyAccent();
    if (systemDark && systemDark.addEventListener) {
        systemDark.addEventListener('change', function () { if (prefs.theme === 'system') applyTheme(); });
    }

    // ------------------------------------------------------------------
    // 1) Kenar çubuğunu daralt / genişlet
    // ------------------------------------------------------------------
    var sidebarToggle = document.getElementById('sidebarToggle');
    if (sidebarToggle) {
        var applySidebar = function (collapsed) {
            root.classList.toggle('sidebar-collapsed', collapsed);
            sidebarToggle.setAttribute('aria-expanded', String(!collapsed));
            var text = collapsed ? 'Menüyü genişlet' : 'Menüyü daralt';
            sidebarToggle.setAttribute('title', text);
            sidebarToggle.setAttribute('aria-label', text);
        };

        applySidebar(root.classList.contains('sidebar-collapsed'));

        sidebarToggle.addEventListener('click', function () {
            var collapsed = !root.classList.contains('sidebar-collapsed');
            applySidebar(collapsed);
            try { localStorage.setItem('sidebarCollapsed', collapsed ? '1' : '0'); } catch (e) { }
        });
    }

    // ------------------------------------------------------------------
    // 2) Şifreyi göster / gizle
    // ------------------------------------------------------------------
    document.querySelectorAll('.password-toggle').forEach(function (button) {
        var input = document.getElementById(button.getAttribute('data-target'));
        if (!input) return;

        button.addEventListener('click', function () {
            var show = input.type === 'password';
            input.type = show ? 'text' : 'password';

            var text = show ? 'Şifreyi gizle' : 'Şifreyi göster';
            button.setAttribute('aria-pressed', String(show));
            button.setAttribute('aria-label', text);
            button.setAttribute('title', text);

            var icon = button.querySelector('i');
            icon.classList.toggle('bi-eye', !show);
            icon.classList.toggle('bi-eye-slash', show);

            input.focus();
        });
    });

    // Onay isteyen formlar (ör. kullanıcı silme): mesaj data-confirm özelliğinden okunur.
    document.querySelectorAll('form[data-confirm]').forEach(function (form) {
        form.addEventListener('submit', function (e) {
            if (!window.confirm(form.getAttribute('data-confirm'))) e.preventDefault();
        });
    });

    // ------------------------------------------------------------------
    // 3) Ayarlar penceresi
    // ------------------------------------------------------------------
    function bindRadio(name, key, onChange) {
        document.querySelectorAll('input[name="' + name + '"]').forEach(function (input) {
            input.checked = input.value === prefs[key];
            input.addEventListener('change', function () {
                if (!input.checked) return;
                prefs[key] = input.value;
                savePrefs(prefs);
                onChange();
            });
        });
    }

    function bindSwitch(id, key) {
        var input = document.getElementById(id);
        if (!input) return;
        input.checked = !!prefs[key];
        input.addEventListener('change', function () {
            prefs[key] = input.checked;
            savePrefs(prefs);
            if (key === 'sound' && input.checked) beep(); // Sesin nasıl olduğunu hemen duyur.
        });
    }

    bindRadio('pref-theme', 'theme', applyTheme);
    bindRadio('pref-accent', 'accent', applyAccent);
    bindSwitch('pref-notify', 'notify');
    bindSwitch('pref-sound', 'sound');

    var testButton = document.getElementById('pref-test');
    if (testButton) {
        testButton.addEventListener('click', function () {
            showToast({
                rule: 'Deneme',
                severity: 'Yüksek',
                description: 'Bildirimler böyle görünecek. Yeni yüksek önemli bir uyarı oluştuğunda burada belirir.',
                detectedAt: new Date().toLocaleString('tr-TR', { dateStyle: 'short', timeStyle: 'short' }),
                url: null
            });
            if (prefs.sound) beep();
        });
    }

    // ------------------------------------------------------------------
    // 4) Ses: kısa iki tonlu uyarı (ses dosyası gerekmez, Web Audio ile üretilir)
    // ------------------------------------------------------------------
    var audioContext = null;

    function beep() {
        try {
            var Ctx = window.AudioContext || window.webkitAudioContext;
            if (!Ctx) return;
            audioContext = audioContext || new Ctx();
            if (audioContext.state === 'suspended') audioContext.resume();

            [0, 0.18].forEach(function (offset, i) {
                var osc = audioContext.createOscillator();
                var gain = audioContext.createGain();
                var start = audioContext.currentTime + offset;
                osc.type = 'sine';
                osc.frequency.value = i === 0 ? 880 : 660;
                gain.gain.setValueAtTime(0.0001, start);
                gain.gain.exponentialRampToValueAtTime(0.15, start + 0.02);
                gain.gain.exponentialRampToValueAtTime(0.0001, start + 0.15);
                osc.connect(gain).connect(audioContext.destination);
                osc.start(start);
                osc.stop(start + 0.16);
            });
        } catch (e) { /* Tarayıcı izin vermezse sessizce geç. */ }
    }

    // ------------------------------------------------------------------
    // 5) Ekran bildirimi (Bootstrap toast)
    // ------------------------------------------------------------------
    function el(tag, className, text) {
        var node = document.createElement(tag);
        if (className) node.className = className;
        if (text !== undefined) node.textContent = text; // textContent: açıklama HTML olarak yorumlanmaz.
        return node;
    }

    function showToast(item) {
        var stack = document.getElementById('toastStack');
        if (!stack || !window.bootstrap) return;

        var toast = el('div', 'toast alert-toast');
        toast.setAttribute('role', 'alert');
        toast.setAttribute('aria-live', 'assertive');
        toast.setAttribute('aria-atomic', 'true');

        var header = el('div', 'toast-header');
        var icon = el('i', 'bi bi-shield-exclamation me-2');
        icon.style.color = 'var(--lvl-critical)';
        header.appendChild(icon);
        header.appendChild(el('strong', 'me-auto', 'Yeni uyarı · ' + item.rule));
        header.appendChild(el('small', 'muted', item.detectedAt));
        var close = el('button', 'btn-close');
        close.type = 'button';
        close.setAttribute('data-bs-dismiss', 'toast');
        close.setAttribute('aria-label', 'Kapat');
        header.appendChild(close);

        var body = el('div', 'toast-body');
        body.appendChild(el('div', '', item.description));
        if (item.url) {
            var link = el('a', 'd-inline-block mt-2', 'İncele →');
            link.href = item.url;
            body.appendChild(link);
        }

        toast.appendChild(header);
        toast.appendChild(body);
        stack.appendChild(toast);

        var instance = new bootstrap.Toast(toast, { delay: 10000 });
        toast.addEventListener('hidden.bs.toast', function () { toast.remove(); });
        instance.show();
    }

    // ------------------------------------------------------------------
    // 6) Yeni uyarı rozeti ve bildirimler: sunucuyu yarım dakikada bir yokla
    // ------------------------------------------------------------------
    var latestUrl = document.body.getAttribute('data-latest-url');
    var onAnomalyPage = document.body.getAttribute('data-page') === 'Anomaly';
    var badge = document.getElementById('anomalyBadge');
    var POLL_MS = 30000;

    function updateBadge(count) {
        if (!badge) return;
        if (count > 0) {
            badge.textContent = count > 99 ? '99+' : String(count);
            badge.hidden = false;
            badge.setAttribute('aria-label', count + ' yeni uyarı');
        } else {
            badge.hidden = true;
        }
    }

    function poll() {
        if (!latestUrl || document.hidden) return;

        var lastSeen = getNumber('lastSeenAnomalyId');         // Uyarılar sayfasına en son bakıldığında en yeni uyarı
        var lastNotified = getNumber('lastNotifiedAnomalyId'); // En son bildirim gösterilen uyarı

        // Sunucu, lastSeen'den sonra oluşan uyarı sayısını ve en yeni birkaç uyarıyı döner.
        fetch(latestUrl + '?afterId=' + (lastSeen || 0), { headers: { 'Accept': 'application/json' }, credentials: 'same-origin' })
            .then(function (r) {
                var type = r.headers.get('content-type') || '';
                return r.ok && type.indexOf('application/json') !== -1 ? r.json() : null; // Oturum düştüyse sessizce geç.
            })
            .then(function (data) {
                if (!data) return;

                // İlk kez kullanan biri için geçmiş uyarıları "yeni" sayma.
                if (lastSeen === null || onAnomalyPage) {
                    setNumber('lastSeenAnomalyId', data.latestId);
                    updateBadge(0);
                } else {
                    updateBadge(data.newCount);
                }
                if (lastNotified === null) {
                    setNumber('lastNotifiedAnomalyId', data.latestId);
                    return;
                }

                // Bildirim: daha önce bildirilmemiş, yüksek önemli uyarılar (eskiden yeniye, en fazla 3).
                var fresh = data.items
                    .filter(function (a) { return a.id > lastNotified && a.isHigh; })
                    .sort(function (a, b) { return a.id - b.id; });

                if (prefs.notify && fresh.length > 0) {
                    fresh.slice(-3).forEach(showToast);
                    if (prefs.sound) beep();
                }
                if (data.latestId > lastNotified) setNumber('lastNotifiedAnomalyId', data.latestId);
            })
            .catch(function () { /* Ağ hatası: bir sonraki yoklamada tekrar denenir. */ });
    }

    if (latestUrl) {
        poll();
        setInterval(poll, POLL_MS);
        document.addEventListener('visibilitychange', function () { if (!document.hidden) poll(); });
    }
})();
