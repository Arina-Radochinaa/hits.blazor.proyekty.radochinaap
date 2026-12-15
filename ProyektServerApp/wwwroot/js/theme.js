window.themeHelper = {
    apply: function (theme) {
        document.body.classList.remove('theme-sky');
        if (theme === 'sky') document.body.classList.add('theme-sky');
        localStorage.setItem('theme', theme);
    },
    init: function () {
        const saved = localStorage.getItem('theme');
        if (saved === 'sky') document.body.classList.add('theme-sky');
    }
};