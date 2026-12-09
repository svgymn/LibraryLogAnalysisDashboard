// Log Paneli – küçük arayüz davranışları.
(function () {
    // 1) Kenar çubuğunu daralt / genişlet. Tercih tarayıcıda (localStorage) saklanır.
    var toggle = document.getElementById('sidebarToggle');
    if (toggle) {
        var root = document.documentElement;

        var apply = function (collapsed) {
            root.classList.toggle('sidebar-collapsed', collapsed);
            toggle.setAttribute('aria-expanded', String(!collapsed));
            var text = collapsed ? 'Menüyü genişlet' : 'Menüyü daralt';
            toggle.setAttribute('title', text);
            toggle.setAttribute('aria-label', text);
        };

        apply(root.classList.contains('sidebar-collapsed'));

        toggle.addEventListener('click', function () {
            var collapsed = !root.classList.contains('sidebar-collapsed');
            apply(collapsed);
            try { localStorage.setItem('sidebarCollapsed', collapsed ? '1' : '0'); } catch (e) { }
        });
    }

    // 2) Şifreyi göster / gizle.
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
})();
